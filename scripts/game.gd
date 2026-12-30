extends Node3D
## Standalone Godot 4.8 VR quiz prototype for Meta Quest.
## This is an offline prototype. Online rooms and voice need a real backend.

const PROFILE_PATH := "user://bvr_profile.cfg"
const BUTTON_LAYER := 2

const QUESTIONS: Array[Dictionary] = [
	{
		"prompt": "Which planet is known as the Red Planet?",
		"answers": ["Venus", "Mars", "Jupiter", "Mercury"],
		"correct": 1,
		"explanation": "Mars looks reddish because iron minerals in its soil have oxidized."
	},
	{
		"prompt": "What is the largest ocean on Earth?",
		"answers": ["Atlantic", "Indian", "Pacific", "Arctic"],
		"correct": 2,
		"explanation": "The Pacific Ocean is the largest and deepest ocean on Earth."
	},
	{
		"prompt": "How many sides does a hexagon have?",
		"answers": ["Five", "Six", "Seven", "Eight"],
		"correct": 1,
		"explanation": "A hexagon is a polygon with six sides."
	},
	{
		"prompt": "Which gas do plants absorb from the air?",
		"answers": ["Oxygen", "Nitrogen", "Carbon dioxide", "Helium"],
		"correct": 2,
		"explanation": "Plants use carbon dioxide, water, and light during photosynthesis."
	},
	{
		"prompt": "What is the closest star to Earth?",
		"answers": ["Sirius", "The Sun", "Proxima Centauri", "Polaris"],
		"correct": 1,
		"explanation": "The Sun is our nearest star and the center of our solar system."
	}
]

@onready var xr_origin: XROrigin3D = $XROrigin3D
@onready var xr_camera: XRCamera3D = $XROrigin3D/XRCamera3D
@onready var left_hand: XRController3D = $XROrigin3D/LeftHand
@onready var right_hand: XRController3D = $XROrigin3D/RightHand

var xr_interface: XRInterface
var ui_root: Node3D
var preview_root: Node3D
var right_ray: RayCast3D
var pointer_mesh: ImmediateMesh
var hovered_button: Area3D
var trigger_was_pressed := false
var current_screen := "menu"
var selected_mode := "Quiz Rush"
var question_index := 0
var score := 0
var correct_answers := 0
var input_locked := false
var tokens := 0
var best_score := 0
var last_daily_reward := ""
var status_detail := "Offline practice • Quest 3 OpenXR"

var panel_material: StandardMaterial3D
var pointer_material: StandardMaterial3D
var accent_material: StandardMaterial3D
var button_material: StandardMaterial3D


func _ready() -> void:
	Engine.max_fps = 90
	_load_profile()
	_create_materials()
	_initialize_openxr()
	_create_world()
	_create_ui_roots()
	_add_controller_hand_visual(left_hand, Color(0.28, 0.82, 0.94))
	_add_controller_hand_visual(right_hand, Color(0.25, 0.92, 0.72))
	_setup_right_pointer()
	_show_menu()


func _initialize_openxr() -> void:
	xr_interface = XRServer.find_interface("OpenXR")
	if xr_interface == null:
		push_warning("OpenXR interface was not found. Desktop preview can still be used.")
		xr_origin.position.y = 1.6
		return

	if not xr_interface.is_initialized():
		if not xr_interface.initialize():
			push_warning("OpenXR could not initialize. Check that the app is running on a supported headset.")
			xr_origin.position.y = 1.6
			return

	get_viewport().use_xr = true
	print("OpenXR initialized for Blooket VR Unofficial.")


func _create_materials() -> void:
	panel_material = _make_material(Color(0.035, 0.065, 0.13))
	button_material = _make_material(Color(0.08, 0.22, 0.40))
	accent_material = _make_material(Color(0.02, 0.52, 0.43))
	pointer_material = _make_material(Color(0.15, 1.0, 0.83))
	pointer_material.shading_mode = BaseMaterial3D.SHADING_MODE_UNSHADED


func _make_material(color: Color) -> StandardMaterial3D:
	var material := StandardMaterial3D.new()
	material.albedo_color = color
	material.roughness = 0.82
	return material


func _create_world() -> void:
	var world_root := Node3D.new()
	world_root.name = "LobbyEnvironment"
	add_child(world_root)

	var floor := MeshInstance3D.new()
	floor.name = "LobbyFloor"
	var floor_mesh := PlaneMesh.new()
	floor_mesh.size = Vector2(32.0, 32.0)
	floor.mesh = floor_mesh
	floor.position = Vector3(0.0, -0.04, -3.0)
	floor.material_override = _make_material(Color(0.055, 0.09, 0.14))
	world_root.add_child(floor)

	_add_world_box(world_root, "BackWall", Vector3(13.0, 5.0, 0.25), Vector3(0.0, 2.35, -8.0), Color(0.055, 0.08, 0.15))
	_add_world_box(world_root, "LeftPillar", Vector3(0.22, 3.2, 0.22), Vector3(-4.0, 1.55, -2.8), Color(0.05, 0.72, 0.62))
	_add_world_box(world_root, "RightPillar", Vector3(0.22, 3.2, 0.22), Vector3(4.0, 1.55, -2.8), Color(0.05, 0.72, 0.62))
	_add_world_box(world_root, "Stage", Vector3(2.0, 0.22, 1.2), Vector3(-3.0, 0.12, -3.7), Color(0.1, 0.18, 0.29))
	_create_block_character(world_root, Vector3(-3.0, 0.24, -3.7))

	var light := DirectionalLight3D.new()
	light.name = "LobbySun"
	light.rotation_degrees = Vector3(-48.0, -28.0, 0.0)
	light.light_energy = 1.15
	world_root.add_child(light)


func _add_world_box(parent: Node3D, box_name: String, size: Vector3, at: Vector3, color: Color) -> MeshInstance3D:
	var instance := MeshInstance3D.new()
	instance.name = box_name
	var box := BoxMesh.new()
	box.size = size
	instance.mesh = box
	instance.position = at
	instance.material_override = _make_material(color)
	parent.add_child(instance)
	return instance


func _create_block_character(parent: Node3D, at: Vector3) -> void:
	var avatar := Node3D.new()
	avatar.name = "OriginalBlockAvatar"
	avatar.position = at
	parent.add_child(avatar)

	_add_world_box(avatar, "AvatarBody", Vector3(0.55, 0.7, 0.32), Vector3(0.0, 0.82, 0.0), Color(0.13, 0.55, 0.83))
	_add_world_box(avatar, "AvatarHead", Vector3(0.48, 0.48, 0.42), Vector3(0.0, 1.43, 0.0), Color(0.94, 0.73, 0.52))
	_add_world_box(avatar, "AvatarLeftLeg", Vector3(0.19, 0.48, 0.22), Vector3(-0.15, 0.24, 0.0), Color(0.16, 0.22, 0.38))
	_add_world_box(avatar, "AvatarRightLeg", Vector3(0.19, 0.48, 0.22), Vector3(0.15, 0.24, 0.0), Color(0.16, 0.22, 0.38))


func _create_ui_roots() -> void:
	ui_root = Node3D.new()
	ui_root.name = "WorldSpaceQuizPanel"
	ui_root.position = Vector3(0.0, 1.55, -2.55)
	add_child(ui_root)

	preview_root = Node3D.new()
	preview_root.name = "ModePreviewObjects"
	add_child(preview_root)


func _add_controller_hand_visual(controller: XRController3D, hand_color: Color) -> void:
	# Simple visible hand model attached to each tracked controller.
	# Articulated optical hand tracking is a separate, not-yet-integrated feature.
	var hand_material := _make_material(hand_color)
	var palm := MeshInstance3D.new()
	palm.name = "VisibleHandPalm"
	var palm_mesh := BoxMesh.new()
	palm_mesh.size = Vector3(0.105, 0.045, 0.13)
	palm.mesh = palm_mesh
	palm.position = Vector3(0.0, -0.015, -0.035)
	palm.material_override = hand_material
	controller.add_child(palm)

	for finger_index in range(4):
		var finger := MeshInstance3D.new()
		finger.name = "VisibleFinger" + str(finger_index + 1)
		var finger_mesh := CapsuleMesh.new()
		finger_mesh.radius = 0.012
		finger_mesh.height = 0.095
		finger.mesh = finger_mesh
		finger.position = Vector3(-0.036 + finger_index * 0.024, -0.005, -0.13)
		finger.rotation_degrees.x = 90.0
		finger.material_override = hand_material
		controller.add_child(finger)


func _setup_right_pointer() -> void:
	right_ray = RayCast3D.new()
	right_ray.name = "RightControllerRay"
	right_ray.target_position = Vector3(0.0, 0.0, -8.0)
	right_ray.collision_mask = BUTTON_LAYER
	right_ray.collide_with_areas = true
	right_ray.collide_with_bodies = false
	right_ray.enabled = true
	right_hand.add_child(right_ray)

	pointer_mesh = ImmediateMesh.new()
	var pointer_instance := MeshInstance3D.new()
	pointer_instance.name = "ControllerPointerLine"
	pointer_instance.mesh = pointer_mesh
	pointer_instance.material_override = pointer_material
	right_hand.add_child(pointer_instance)


func _process(_delta: float) -> void:
	if right_ray == null:
		return

	right_ray.force_raycast_update()
	var next_hover := right_ray.get_collider() as Area3D
	if next_hover != hovered_button:
		_set_hovered_button(next_hover)

	_update_pointer_line()
	var trigger_pressed := right_hand.is_button_pressed("trigger_click")
	if trigger_pressed and not trigger_was_pressed and is_instance_valid(hovered_button):
		_activate_button(hovered_button)
	trigger_was_pressed = trigger_pressed


func _update_pointer_line() -> void:
	var endpoint := right_ray.target_position
	if right_ray.is_colliding():
		endpoint = right_ray.to_local(right_ray.get_collision_point())

	pointer_mesh.clear_surfaces()
	pointer_mesh.surface_begin(Mesh.PRIMITIVE_LINES, pointer_material)
	pointer_mesh.surface_add_vertex(Vector3.ZERO)
	pointer_mesh.surface_add_vertex(endpoint)
	pointer_mesh.surface_end()


func _set_hovered_button(next_button: Area3D) -> void:
	if is_instance_valid(hovered_button):
		var old_visual := hovered_button.get_node_or_null("ButtonVisual") as MeshInstance3D
		if old_visual != null:
			old_visual.material_override = hovered_button.get_meta("normal_material")

	hovered_button = next_button

	if is_instance_valid(hovered_button):
		var visual := hovered_button.get_node_or_null("ButtonVisual") as MeshInstance3D
		if visual != null:
			visual.material_override = hovered_button.get_meta("hover_material")


func _unhandled_input(event: InputEvent) -> void:
	if event is InputEventMouseButton and event.pressed and event.button_index == MOUSE_BUTTON_LEFT:
		var camera := get_viewport().get_camera_3d()
		if camera == null:
			return
		var origin := camera.project_ray_origin(event.position)
		var direction := camera.project_ray_normal(event.position)
		var query := PhysicsRayQueryParameters3D.create(origin, origin + direction * 12.0)
		query.collision_mask = BUTTON_LAYER
		query.collide_with_areas = true
		var hit := get_world_3d().direct_space_state.intersect_ray(query)
		if not hit.is_empty():
			_activate_button(hit.get("collider") as Area3D)


func _create_panel(title: String, subtitle: String, detail: String) -> void:
	_clear_panel()
	var panel := MeshInstance3D.new()
	panel.name = "PanelBackground"
	var panel_mesh := BoxMesh.new()
	panel_mesh.size = Vector3(4.65, 3.25, 0.12)
	panel.mesh = panel_mesh
	panel.position = Vector3(0.0, 0.0, -0.06)
	panel.material_override = panel_material
	ui_root.add_child(panel)

	_add_label(title, Vector3(0.0, 1.23, 0.02), 44, Color.WHITE)
	_add_label(subtitle, Vector3(0.0, 0.91, 0.02), 27, Color(0.44, 0.92, 0.85))
	_add_label(detail, Vector3(0.0, 0.63, 0.02), 20, Color(0.78, 0.84, 0.93))


func _clear_panel() -> void:
	if ui_root == null:
		return
	for child in ui_root.get_children():
		ui_root.remove_child(child)
		child.queue_free()
	hovered_button = null


func _add_label(value: String, at: Vector3, size: int, color: Color) -> Label3D:
	var label := Label3D.new()
	label.text = value
	label.position = at
	label.font_size = size
	label.pixel_size = 0.00165
	label.modulate = color
	label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	label.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	label.outline_size = 6
	label.outline_modulate = Color(0.01, 0.025, 0.05, 0.95)
	label.no_depth_test = true
	ui_root.add_child(label)
	return label


func _add_button(label_text: String, at: Vector3, size: Vector2, action: String, accent := false) -> Area3D:
	var area := Area3D.new()
	area.name = "Button_" + action
	area.position = Vector3(at.x, at.y, 0.15)
	area.collision_layer = BUTTON_LAYER
	area.collision_mask = 0
	area.set_meta("action", action)
	ui_root.add_child(area)

	var collision := CollisionShape3D.new()
	var shape := BoxShape3D.new()
	shape.size = Vector3(size.x, size.y, 0.18)
	collision.shape = shape
	area.add_child(collision)

	var visual := MeshInstance3D.new()
	visual.name = "ButtonVisual"
	var box := BoxMesh.new()
	box.size = Vector3(size.x, size.y, 0.11)
	visual.mesh = box
	var normal := accent_material if accent else button_material
	var hover := _make_material(Color(0.10, 0.72, 0.64))
	visual.material_override = normal
	area.add_child(visual)

	var text := Label3D.new()
	text.name = "ButtonLabel"
	text.text = label_text
	text.position = Vector3(0.0, 0.0, 0.075)
	text.font_size = 25
	text.pixel_size = 0.0016
	text.modulate = Color.WHITE
	text.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	text.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	text.outline_size = 5
	text.outline_modulate = Color(0.01, 0.02, 0.04, 0.95)
	text.no_depth_test = true
	area.add_child(text)

	area.set_meta("normal_material", normal)
	area.set_meta("hover_material", hover)
	return area


func _activate_button(area: Area3D) -> void:
	if not is_instance_valid(area):
		return
	var action := str(area.get_meta("action", ""))

	# Quiz answer buttons are generated with the "answer_<index>" action key.
	if action.begins_with("answer_"):
		_submit_answer(action.substr(7).to_int())
		return

	match action:
		"play":
			_show_modes()
		"quiz_rush":
			_start_quiz("Quiz Rush")
		"treasure_trivia":
			_start_quiz("Treasure Trivia")
		"fishing":
			_show_fishing_frenzy()
		"sets":
			_show_question_sets()
		"locker":
			_show_locker()
		"daily":
			_claim_daily_reward()
		"online":
			_show_online_notice()
		"back":
			_show_menu()
		"continue":
			_next_question()
		"again":
			_start_quiz(selected_mode)
		"results_menu":
			_show_menu()
		"play_set":
			_start_quiz("Quiz Rush")
		"voice_info":
			_show_voice_notice()
		_:
			status_detail = "That button is not connected yet."
			_show_menu()


func _show_menu() -> void:
	current_screen = "menu"
	_clear_preview()
	_create_panel("BLOOKET VR UNOFFICIAL", "A VR quiz adventure", "TOKENS: %d     BEST SCORE: %d" % [tokens, best_score])
	_add_button("PLAY", Vector3(-1.08, 0.18, 0.0), Vector2(1.9, 0.38), "play", true)
	_add_button("QUESTION SETS", Vector3(1.08, 0.18, 0.0), Vector2(1.9, 0.38), "sets")
	_add_button("CHARACTER LOCKER", Vector3(-1.08, -0.36, 0.0), Vector2(1.9, 0.38), "locker")
	_add_button("FISHING FRENZY", Vector3(1.08, -0.36, 0.0), Vector2(1.9, 0.38), "fishing", true)
	_add_button("FREE DAILY REWARD", Vector3(0.0, -0.91, 0.0), Vector2(2.25, 0.36), "daily")
	_add_label(status_detail, Vector3(0.0, -1.28, 0.02), 17, Color(0.65, 0.74, 0.86))


func _show_modes() -> void:
	current_screen = "modes"
	_create_panel("CHOOSE A GAME MODE", "Select a way to play", "Each mode uses the same starter question set.")
	_add_button("QUIZ RUSH", Vector3(-1.08, 0.28, 0.0), Vector2(1.9, 0.42), "quiz_rush", true)
	_add_button("TREASURE TRIVIA", Vector3(1.08, 0.28, 0.0), Vector2(1.9, 0.42), "treasure_trivia")
	_add_button("FISHING FRENZY PREVIEW", Vector3(0.0, -0.35, 0.0), Vector2(2.8, 0.42), "fishing", true)
	_add_button("BACK", Vector3(0.0, -0.98, 0.0), Vector2(1.45, 0.34), "back")


func _show_question_sets() -> void:
	current_screen = "sets"
	_create_panel("QUESTION SET LIBRARY", "Starter set: General Knowledge", "%d sample questions are included." % QUESTIONS.size())
	_add_label("The online library and set creator are not connected yet.", Vector3(0.0, 0.25, 0.02), 22, Color.WHITE)
	_add_button("PLAY STARTER SET", Vector3(0.0, -0.38, 0.0), Vector2(2.25, 0.42), "play_set", true)
	_add_button("BACK", Vector3(0.0, -1.00, 0.0), Vector2(1.45, 0.34), "back")


func _show_locker() -> void:
	current_screen = "locker"
	_create_panel("CHARACTER LOCKER", "Your block-style character", "TOKEN WALLET: %d" % tokens)
	_add_label("Original character and cosmetic editor prototype.", Vector3(0.0, 0.28, 0.02), 22, Color.WHITE)
	_add_button("BACK", Vector3(0.0, -0.70, 0.0), Vector2(1.45, 0.36), "back")


func _show_online_notice() -> void:
	current_screen = "online"
	_create_panel("ONLINE PLAY", "Multiplayer is not connected yet", "This build is currently offline.")
	_add_label("Room codes, synced players, matchmaking, and cross-play need a hosted game server.", Vector3(0.0, 0.20, 0.02), 20, Color.WHITE)
	_add_label("No fake players or simulated online matches are shown.", Vector3(0.0, -0.12, 0.02), 18, Color(0.68, 0.78, 0.9))
	_add_button("BACK", Vector3(0.0, -0.78, 0.0), Vector2(1.45, 0.36), "back")


func _show_voice_notice() -> void:
	current_screen = "voice"
	_create_panel("MATCH VOICE CHAT", "Voice backend not connected", "The previous Unity Vivox integration does not run in Godot.")
	_add_label("A Godot multiplayer voice provider and secure room service must be integrated before voice works.", Vector3(0.0, 0.12, 0.02), 19, Color.WHITE)
	_add_button("BACK TO FISHING FRENZY", Vector3(0.0, -0.65, 0.0), Vector2(2.8, 0.36), "fishing")


func _show_fishing_frenzy() -> void:
	current_screen = "fishing"
	_clear_preview()
	_create_fishing_docks()
	_create_panel("FISHING FRENZY", "Separate docks around one shared pool", "Preview scene • no online players connected")
	_add_label("The planned online mode uses one shared voice room per match.", Vector3(0.0, 0.22, 0.02), 19, Color.WHITE)
	_add_button("VOICE CHAT STATUS", Vector3(0.0, -0.38, 0.0), Vector2(2.25, 0.38), "voice_info")
	_add_button("BACK TO MODES", Vector3(0.0, -0.94, 0.0), Vector2(2.0, 0.34), "back", true)


func _create_fishing_docks() -> void:
	var pool := MeshInstance3D.new()
	pool.name = "SharedFishingPool"
	var pool_mesh := CylinderMesh.new()
	pool_mesh.top_radius = 1.35
	pool_mesh.bottom_radius = 1.35
	pool_mesh.height = 0.18
	pool.mesh = pool_mesh
	pool.position = Vector3(0.0, 0.05, -7.0)
	pool.material_override = _make_material(Color(0.03, 0.34, 0.56))
	preview_root.add_child(pool)

	for dock_index in range(6):
		var angle := TAU * float(dock_index) / 6.0
		var dock_position := Vector3(cos(angle) * 2.65, 0.16, -7.0 + sin(angle) * 2.65)
		var dock := MeshInstance3D.new()
		dock.name = "PlayerDock" + str(dock_index + 1)
		var dock_mesh := BoxMesh.new()
		dock_mesh.size = Vector3(1.15, 0.22, 0.92)
		dock.mesh = dock_mesh
		dock.position = dock_position
		dock.rotation.y = -angle
		dock.material_override = _make_material(Color(0.36 + 0.06 * dock_index, 0.24 + 0.04 * dock_index, 0.12))
		preview_root.add_child(dock)

		var dock_label := Label3D.new()
		dock_label.text = "DOCK " + str(dock_index + 1)
		dock_label.position = dock_position + Vector3(0.0, 0.45, 0.0)
		dock_label.font_size = 25
		dock_label.pixel_size = 0.0017
		dock_label.modulate = Color.WHITE
		dock_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
		preview_root.add_child(dock_label)


func _clear_preview() -> void:
	if preview_root == null:
		return
	for child in preview_root.get_children():
		preview_root.remove_child(child)
		child.queue_free()


func _start_quiz(mode_name: String) -> void:
	selected_mode = mode_name
	question_index = 0
	score = 0
	correct_answers = 0
	input_locked = false
	_show_question()


func _show_question() -> void:
	current_screen = "quiz"
	input_locked = false
	var question: Dictionary = QUESTIONS[question_index]
	_create_panel(selected_mode.to_upper(), "QUESTION %d / %d" % [question_index + 1, QUESTIONS.size()], "SCORE: %d     CORRECT: %d" % [score, correct_answers])
	_add_label(str(question["prompt"]), Vector3(0.0, 0.36, 0.03), 27, Color.WHITE)
	var answers: Array = question["answers"]
	for answer_index in range(answers.size()):
		var column := -1.08 if answer_index % 2 == 0 else 1.08
		var row := -0.28 if answer_index < 2 else -0.76
		_add_button(str(answer_index + 1) + ". " + str(answers[answer_index]), Vector3(column, row, 0.0), Vector2(1.95, 0.36), "answer_" + str(answer_index), answer_index == 1)
	_add_label("Point at an answer and press the right trigger.", Vector3(0.0, -1.23, 0.02), 16, Color(0.68, 0.78, 0.9))


func _submit_answer(answer_index: int) -> void:
	if current_screen != "quiz" or input_locked:
		return
	input_locked = true
	var question: Dictionary = QUESTIONS[question_index]
	var correct := answer_index == int(question["correct"])
	var points := 150 if selected_mode == "Treasure Trivia" else 100
	if correct:
		score += points
		correct_answers += 1
	_create_panel("CORRECT!" if correct else "NOT QUITE!", str(question["explanation"]), "ROUND SCORE: %d" % score)
	_add_label(("+%d points" % points) if correct else "Keep learning - each question is practice.", Vector3(0.0, 0.18, 0.02), 22, Color(0.44, 0.92, 0.85) if correct else Color.WHITE)
	_add_button("CONTINUE", Vector3(0.0, -0.55, 0.0), Vector2(1.85, 0.40), "continue", true)


func _next_question() -> void:
	question_index += 1
	if question_index >= QUESTIONS.size():
		_show_results()
	else:
		_show_question()


func _show_results() -> void:
	current_screen = "results"
	var tokens_earned := max(5, correct_answers * 5 + int(score / 100))
	tokens += tokens_earned
	best_score = max(best_score, score)
	_save_profile()
	_create_panel("ROUND COMPLETE", "You finished " + selected_mode, "CORRECT: %d / %d     TOKENS EARNED: %d" % [correct_answers, QUESTIONS.size(), tokens_earned])
	_add_label("FINAL SCORE: %d" % score, Vector3(0.0, 0.30, 0.02), 34, Color(1.0, 0.84, 0.34))
	_add_label("TOKEN WALLET: %d     PERSONAL BEST: %d" % [tokens, best_score], Vector3(0.0, -0.04, 0.02), 19, Color.WHITE)
	_add_button("PLAY AGAIN", Vector3(-1.05, -0.68, 0.0), Vector2(1.85, 0.40), "again", true)
	_add_button("MAIN MENU", Vector3(1.05, -0.68, 0.0), Vector2(1.85, 0.40), "results_menu")


func _claim_daily_reward() -> void:
	var today := Time.get_date_string_from_system()
	if today == last_daily_reward:
		status_detail = "Today's free reward was already claimed."
	else:
		last_daily_reward = today
		tokens += 25
		status_detail = "Daily reward claimed: +25 tokens!"
		_save_profile()
	_show_menu()


func _load_profile() -> void:
	var profile := ConfigFile.new()
	if profile.load(PROFILE_PATH) == OK:
		tokens = int(profile.get_value("progress", "tokens", 0))
		best_score = int(profile.get_value("progress", "best_score", 0))
		last_daily_reward = str(profile.get_value("progress", "last_daily_reward", ""))


func _save_profile() -> void:
	var profile := ConfigFile.new()
	profile.set_value("progress", "tokens", tokens)
	profile.set_value("progress", "best_score", best_score)
	profile.set_value("progress", "last_daily_reward", last_daily_reward)
	var error := profile.save(PROFILE_PATH)
	if error != OK:
		push_warning("Could not save local profile: " + error_string(error))
