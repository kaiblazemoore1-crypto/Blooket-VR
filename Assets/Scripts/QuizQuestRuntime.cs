using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace BlooketVRUnofficial
{
    /// <summary>
    /// Creates a small playable quiz automatically when a scene starts.
    /// The same scene supports mouse clicks in the Editor and controller-ray
    /// clicks on a headset. This is a prototype foundation, not a network game.
    /// </summary>
    public class QuizQuestRuntime : MonoBehaviour
    {
        private enum Screen { Menu, Modes, Quiz, Results, Sets, Locker, FishingPreview }
        private Screen screen = Screen.Menu;

        private readonly List<GameObject> dynamicObjects = new List<GameObject>();
        private readonly List<QuizQuestionData> questions = new List<QuizQuestionData>();
        private readonly List<InputDevice> controllerDevices = new List<InputDevice>();
        private readonly Dictionary<int, LineRenderer> controllerPointers = new Dictionary<int, LineRenderer>();
        private Material pointerMaterial;
        private int questionIndex;
        private int score;
        private int answered;
        private string selectedMode = "Quiz Rush";
        private TextMesh statusText;
        private Camera gameCamera;
        private Material panelMaterial;
        private Material buttonMaterial;
        private Material accentMaterial;
        private Material floorMaterial;
        private bool inputLocked;
        private bool rewardAwarded;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoStart()
        {
            if (FindObjectOfType<QuizQuestRuntime>() == null)
            {
                var root = new GameObject("Blooket VR Unofficial Runtime");
                root.AddComponent<QuizQuestRuntime>();
            }
        }

        private void Awake()
        {
            Application.targetFrameRate = 90;
            CreateMaterials();
            EnsureCameraAndLighting();
            if (GetComponent<VisibleXRHands>() == null)
                gameObject.AddComponent<VisibleXRHands>();
            CreateRoom();
            questions.AddRange(StarterQuestionSet.Create());
            ShowMenu();
        }

        private void Update()
        {
            HandleMouseInput();
            HandleXRControllerInput();
        }

        private void CreateMaterials()
        {
            panelMaterial = MakeMaterial(new Color(0.075f, 0.10f, 0.20f));
            buttonMaterial = MakeMaterial(new Color(0.12f, 0.30f, 0.55f));
            accentMaterial = MakeMaterial(new Color(0.12f, 0.72f, 0.62f));
            floorMaterial = MakeMaterial(new Color(0.10f, 0.13f, 0.20f));
            Shader lineShader = Shader.Find("Unlit/Color");
            if (lineShader == null)
                lineShader = Shader.Find("Sprites/Default");
            if (lineShader == null)
                lineShader = Shader.Find("Standard");

            pointerMaterial = new Material(lineShader);
            pointerMaterial.color = new Color(0.18f, 0.95f, 0.86f);
        }

        private Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Unlit/Color");
            var material = new Material(shader);
            material.color = color;
            return material;
        }

        private void EnsureCameraAndLighting()
        {
            gameCamera = Camera.main;
            if (gameCamera == null)
            {
                var trackingOrigin = new GameObject("XR Tracking Origin");
                trackingOrigin.transform.position = new Vector3(0f, 0f, -5.4f);

                var cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                cameraObject.transform.SetParent(trackingOrigin.transform, false);
                cameraObject.transform.localPosition = new Vector3(0f, 1.65f, 0f);
                cameraObject.transform.localRotation = Quaternion.identity;

                gameCamera = cameraObject.AddComponent<Camera>();
                cameraObject.AddComponent<AudioListener>();
                cameraObject.AddComponent<XrHeadPoseDriver>();
                gameCamera.fieldOfView = 68f;
                gameCamera.nearClipPlane = 0.03f;
                gameCamera.farClipPlane = 100f;
                gameCamera.stereoTargetEye = StereoTargetEyeMask.Both;
            }

            if (FindObjectOfType<Light>() == null)
            {
                var lightObject = new GameObject("QuizQuest Key Light");
                var light = lightObject.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.15f;
                lightObject.transform.rotation = Quaternion.Euler(45f, -25f, 0f);
            }

            RenderSettings.ambientLight = new Color(0.48f, 0.52f, 0.62f);
        }

        private void CreateRoom()
        {
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Lobby Floor";
            floor.transform.position = new Vector3(0f, -0.12f, 1.2f);
            floor.transform.localScale = new Vector3(15f, 0.2f, 15f);
            floor.GetComponent<Renderer>().material = floorMaterial;

            var rearWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rearWall.name = "Lobby Backdrop";
            rearWall.transform.position = new Vector3(0f, 2.0f, 3.0f);
            rearWall.transform.localScale = new Vector3(15f, 4.2f, 0.3f);
            rearWall.GetComponent<Renderer>().material = panelMaterial;

            var leftPillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leftPillar.name = "Left Accent Pillar";
            leftPillar.transform.position = new Vector3(-4.2f, 1.5f, 0.8f);
            leftPillar.transform.localScale = new Vector3(0.18f, 3f, 0.18f);
            leftPillar.GetComponent<Renderer>().material = accentMaterial;

            var rightPillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rightPillar.name = "Right Accent Pillar";
            rightPillar.transform.position = new Vector3(4.2f, 1.5f, 0.8f);
            rightPillar.transform.localScale = new Vector3(0.18f, 3f, 0.18f);
            rightPillar.GetComponent<Renderer>().material = accentMaterial;
        }

        private void ClearDynamic()
        {
            for (int i = 0; i < dynamicObjects.Count; i++)
                if (dynamicObjects[i] != null) Destroy(dynamicObjects[i]);
            dynamicObjects.Clear();
            statusText = null;
            inputLocked = false;
        }

        private void ShowMenu()
        {
            screen = Screen.Menu;
            ClearDynamic();
            CreatePanel("BLOOKET VR UNOFFICIAL", "A fan-made VR quiz adventure",
                "TOKENS: " + PlayerProgress.Tokens + "     BEST SCORE: " + PlayerProgress.BestScore);
            AddButton("PLAY", new Vector3(-1.25f, 1.30f, -0.18f), new Vector3(2.15f, 0.56f, 0.16f), accentMaterial, ShowModes);
            AddButton("QUESTION SETS", new Vector3(1.25f, 1.30f, -0.18f), new Vector3(2.15f, 0.56f, 0.16f), buttonMaterial, ShowSets);
            AddButton("CHARACTER LOCKER", new Vector3(-1.25f, 0.52f, -0.18f), new Vector3(2.15f, 0.56f, 0.16f), buttonMaterial, ShowLocker);
            AddButton("ONLINE PLAY - COMING SOON", new Vector3(1.25f, 0.52f, -0.18f), new Vector3(2.15f, 0.56f, 0.16f), buttonMaterial,
                () => SetStatus("Online rooms need a multiplayer backend. This prototype is currently solo."));
            AddButton("FREE DAILY REWARD", new Vector3(0f, -0.27f, -0.18f), new Vector3(2.35f, 0.46f, 0.16f),
                accentMaterial, ClaimDailyReward);
            AddFooter("Prototype build • Quest controller rays and Editor mouse input");
        }

        private void ShowModes()
        {
            screen = Screen.Modes;
            ClearDynamic();
            CreatePanel("CHOOSE A GAME MODE", "Pick a way to play your questions", "More original modes will be added as development continues.");
            AddButton("QUIZ RUSH", new Vector3(-1.25f, 1.25f, -0.18f), new Vector3(2.15f, 0.62f, 0.16f), accentMaterial,
                () => StartQuiz("Quiz Rush"));
            AddButton("TREASURE TRIVIA", new Vector3(1.25f, 1.25f, -0.18f), new Vector3(2.15f, 0.62f, 0.16f), buttonMaterial,
                () => StartQuiz("Treasure Trivia"));
            AddButton("FISHING FRENZY - DOCK PREVIEW", new Vector3(0f, 0.38f, -0.18f),
                new Vector3(3.0f, 0.54f, 0.16f), accentMaterial, ShowFishingFrenzyPreview);
            AddButton("BACK", new Vector3(0f, -0.28f, -0.18f), new Vector3(1.55f, 0.46f, 0.16f), buttonMaterial, ShowMenu);
            AddFooter("Fishing Frenzy voice joins when online matchmaking supplies a shared match ID.");
        }

        private void ShowFishingFrenzyPreview()
        {
            screen = Screen.FishingPreview;
            ClearDynamic();

            CreatePanel("FISHING FRENZY", "Separate docks around one shared pool",
                "VOICE STATUS: waiting for an online match");
            AddText("Everyone in the same match will hear everyone else, from every dock.",
                new Vector3(0f, 1.55f, -0.22f), 0.064f, Color.white, 34);

            var dockRoot = new GameObject("Fishing Frenzy Dock Circle");
            dockRoot.transform.position = new Vector3(0f, 0f, 0f);
            dockRoot.AddComponent<FishingFrenzyVoiceRoom>();
            dynamicObjects.Add(dockRoot);

            AddButton("VOICE STATUS", new Vector3(-1.1f, 0.45f, -0.18f),
                new Vector3(1.9f, 0.48f, 0.16f), buttonMaterial,
                () => SetStatus(VivoxVoiceChatManager.Instance != null
                    ? VivoxVoiceChatManager.Instance.Status
                    : "Voice joins after an online room supplies its shared match ID."));
            AddButton("BACK TO MODES", new Vector3(1.1f, 0.45f, -0.18f),
                new Vector3(1.9f, 0.48f, 0.16f), accentMaterial, ShowModes);
            AddFooter("Preview only • real voice requires online match IDs and player synchronization.");
        }

        private void StartQuiz(string mode)
        {
            selectedMode = mode;
            questionIndex = 0;
            score = 0;
            answered = 0;
            rewardAwarded = false;
            ShowQuestion();
        }

        private void ShowQuestion()
        {
            screen = Screen.Quiz;
            ClearDynamic();
            QuizQuestionData question = questions[questionIndex];
            CreatePanel(selectedMode.ToUpperInvariant(), "Question " + (questionIndex + 1) + " / " + questions.Count,
                "Score: " + score + "     Correct: " + answered);
            AddText(question.prompt, new Vector3(0f, 1.72f, -0.22f), 0.105f, Color.white, 48);
            for (int i = 0; i < question.answers.Length; i++)
            {
                int answerIndex = i;
                float x = (i % 2 == 0) ? -1.23f : 1.23f;
                float y = (i < 2) ? 0.98f : 0.30f;
                AddButton((i + 1) + ". " + question.answers[i], new Vector3(x, y, -0.18f),
                    new Vector3(2.2f, 0.50f, 0.16f), i == 1 ? accentMaterial : buttonMaterial,
                    () => SubmitAnswer(answerIndex));
            }
            AddFooter("Point at an answer and press the controller trigger • or click in the Editor");
        }

        private void SubmitAnswer(int answerIndex)
        {
            if (inputLocked || screen != Screen.Quiz) return;
            inputLocked = true;
            QuizQuestionData q = questions[questionIndex];
            bool correct = answerIndex == q.correctAnswerIndex;
            int points = selectedMode == "Treasure Trivia" ? 150 : 100;
            if (correct)
            {
                score += points;
                answered++;
            }

            ClearDynamic();
            CreatePanel(correct ? "CORRECT!" : "NOT QUITE!", q.explanation,
                "Your score: " + score);
            AddButton("CONTINUE", new Vector3(0f, 0.62f, -0.18f), new Vector3(2.0f, 0.58f, 0.16f),
                accentMaterial, NextQuestion);
            AddFooter(correct ? ("+" + points + (selectedMode == "Treasure Trivia" ? " treasure points" : " points")) :
                "Keep learning - every question is practice.");
        }

        private void NextQuestion()
        {
            questionIndex++;
            if (questionIndex >= questions.Count)
                ShowResults();
            else
                ShowQuestion();
        }

        private void ShowResults()
        {
            screen = Screen.Results;
            ClearDynamic();
            int tokensEarned = 0;
            if (!rewardAwarded)
            {
                tokensEarned = PlayerProgress.AwardMatch(answered, questions.Count, score);
                rewardAwarded = true;
            }
            CreatePanel("ROUND COMPLETE", "You finished " + selectedMode,
                "Correct: " + answered + " / " + questions.Count + "     Tokens earned: " + tokensEarned);
            AddText("FINAL SCORE: " + score, new Vector3(0f, 1.35f, -0.22f), 0.12f, new Color(1f, 0.86f, 0.35f), 52);
            AddText("TOKEN WALLET: " + PlayerProgress.Tokens + "     PERSONAL BEST: " + PlayerProgress.BestScore,
                new Vector3(0f, 1.02f, -0.22f), 0.060f, Color.white, 32);
            AddButton("PLAY AGAIN", new Vector3(-1.15f, 0.55f, -0.18f), new Vector3(2.0f, 0.56f, 0.16f), accentMaterial,
                () => StartQuiz(selectedMode));
            AddButton("MAIN MENU", new Vector3(1.15f, 0.55f, -0.18f), new Vector3(2.0f, 0.56f, 0.16f), buttonMaterial, ShowMenu);
            AddFooter("Local prototype stats only. Online profiles and leaderboards are not connected yet.");
        }

        private void ShowSets()
        {
            screen = Screen.Sets;
            ClearDynamic();
            CreatePanel("QUESTION SET LIBRARY", "Starter set: General Knowledge", questions.Count + " sample questions are currently loaded.");
            AddText("This screen will grow into a searchable community library and question-set creator.",
                new Vector3(0f, 1.12f, -0.22f), 0.065f, Color.white, 34);
            AddButton("PLAY STARTER SET", new Vector3(0f, 0.42f, -0.18f), new Vector3(2.5f, 0.58f, 0.16f), accentMaterial,
                () => StartQuiz("Quiz Rush"));
            AddButton("BACK", new Vector3(0f, -0.28f, -0.18f), new Vector3(1.5f, 0.48f, 0.16f), buttonMaterial, ShowMenu);
        }

        private void ShowLocker()
        {
            screen = Screen.Locker;
            ClearDynamic();
            CreatePanel("CHARACTER LOCKER", "Your character collection",
                "TOKEN WALLET: " + PlayerProgress.Tokens + "     PERSONAL BEST: " + PlayerProgress.BestScore);
            AddText("Original block-style avatars and accessories will be created for this project.",
                new Vector3(0f, 1.1f, -0.22f), 0.07f, Color.white, 34);
            AddButton("BACK", new Vector3(0f, 0.38f, -0.18f), new Vector3(1.5f, 0.5f, 0.16f), buttonMaterial, ShowMenu);
        }

        private void CreatePanel(string title, string subtitle, string detail)
        {
            var panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panel.name = "UI Panel";
            panel.transform.position = new Vector3(0f, 1.55f, 0.12f);
            panel.transform.localScale = new Vector3(5.3f, 4.1f, 0.22f);
            panel.GetComponent<Renderer>().material = panelMaterial;
            dynamicObjects.Add(panel);

            AddText(title, new Vector3(0f, 2.83f, -0.035f), 0.105f, Color.white, 54);
            AddText(subtitle, new Vector3(0f, 2.42f, -0.035f), 0.065f, new Color(0.48f, 0.91f, 0.86f), 38);
            statusText = AddText(detail, new Vector3(0f, 2.08f, -0.035f), 0.052f, new Color(0.82f, 0.86f, 0.94f), 32);
        }

        private TextMesh AddText(string value, Vector3 position, float characterSize, Color color, int fontSize)
        {
            var textObject = new GameObject("UI Text - " + value);
            textObject.transform.position = position;
            var text = textObject.AddComponent<TextMesh>();
            text.text = value;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.characterSize = characterSize;
            text.fontSize = fontSize;
            text.color = color;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            textObject.GetComponent<MeshRenderer>().sortingOrder = 10;
            dynamicObjects.Add(textObject);
            return text;
        }

        private void AddButton(string label, Vector3 position, Vector3 scale, Material material, System.Action callback)
        {
            var button = GameObject.CreatePrimitive(PrimitiveType.Cube);
            button.name = "Button - " + label;
            button.transform.position = position;
            button.transform.localScale = scale;
            button.GetComponent<Renderer>().material = material;
            var clickable = button.AddComponent<ClickableWorldButton>();
            clickable.Initialize(callback);
            dynamicObjects.Add(button);

            AddText(label, new Vector3(position.x, position.y, position.z - 0.105f),
                0.052f, Color.white, 30);
        }

        private void AddFooter(string text)
        {
            AddText(text, new Vector3(0f, -0.67f, -0.035f), 0.038f, new Color(0.66f, 0.72f, 0.82f), 24);
        }

        private void ClaimDailyReward()
        {
            if (PlayerProgress.TryClaimDailyReward(out int reward))
                SetStatus("Daily reward claimed: +" + reward + " tokens. Wallet: " + PlayerProgress.Tokens);
            else
                SetStatus("Today's free reward was already claimed. Wallet: " + PlayerProgress.Tokens);
        }

        private void SetStatus(string value)
        {
            if (statusText != null) statusText.text = value;
        }

        private void HandleMouseInput()
        {
            if (!Input.GetMouseButtonDown(0) || gameCamera == null) return;
            Ray ray = gameCamera.ScreenPointToRay(Input.mousePosition);
            TryClick(ray);
        }

        private void HandleXRControllerInput()
        {
            if (gameCamera == null) return;

            controllerDevices.Clear();
            InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Controller, controllerDevices);

            InputDevice head = InputDevices.GetDeviceAtXRNode(XRNode.Head);
            Vector3 headLocalPosition = Vector3.zero;
            Quaternion headLocalRotation = Quaternion.identity;
            head.TryGetFeatureValue(CommonUsages.devicePosition, out headLocalPosition);
            head.TryGetFeatureValue(CommonUsages.deviceRotation, out headLocalRotation);

            // Convert controller poses from tracking space into world space.
            Quaternion trackingOriginRotation = gameCamera.transform.rotation * Quaternion.Inverse(headLocalRotation);
            Vector3 trackingOrigin = gameCamera.transform.position - trackingOriginRotation * headLocalPosition;

            foreach (InputDevice device in controllerDevices)
            {
                if (!device.isValid) continue;
                if (!device.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 localPosition)) continue;
                if (!device.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion localRotation)) continue;

                Vector3 worldPosition = trackingOrigin + trackingOriginRotation * localPosition;
                Quaternion worldRotation = trackingOriginRotation * localRotation;
                Ray ray = new Ray(worldPosition, worldRotation * Vector3.forward);
                UpdateControllerPointer(device.deviceId, ray);

                // Selection is deliberately mapped to the index trigger.
                // Read both the digital click and analog trigger value because
                // XR runtimes can expose the trigger differently.
                bool pressed = false;
                device.TryGetFeatureValue(CommonUsages.triggerButton, out pressed);
                if (!pressed && device.TryGetFeatureValue(CommonUsages.trigger, out float triggerValue))
                    pressed = triggerValue >= 0.65f;

                if (pressed)
                {
                    int id = device.deviceId;
                    if (!pressedDevices.Contains(id))
                    {
                        pressedDevices.Add(id);
                        TryClick(ray);
                    }
                }
                else
                {
                    pressedDevices.Remove(device.deviceId);
                }
            }
        }

        private readonly HashSet<int> pressedDevices = new HashSet<int>();
        private readonly Dictionary<int, GameObject> controllerReticles = new Dictionary<int, GameObject>();

        private void UpdateControllerPointer(int deviceId, Ray ray)
        {
            if (pointerMaterial == null) return;

            if (!controllerPointers.TryGetValue(deviceId, out LineRenderer pointer) || pointer == null)
            {
                var pointerObject = new GameObject("Controller Ray " + deviceId);
                pointer = pointerObject.AddComponent<LineRenderer>();
                pointer.useWorldSpace = true;
                pointer.positionCount = 2;
                pointer.startWidth = 0.012f;
                pointer.endWidth = 0.006f;
                pointer.material = pointerMaterial;
                pointer.startColor = new Color(0.18f, 0.98f, 0.88f, 1f);
                pointer.endColor = new Color(0.18f, 0.98f, 0.88f, 0.72f);
                pointer.numCapVertices = 6;
                pointer.alignment = LineAlignment.View;
                pointer.textureMode = LineTextureMode.Stretch;
                controllerPointers[deviceId] = pointer;

                var reticle = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                reticle.name = "Controller Aim Reticle " + deviceId;
                reticle.transform.localScale = Vector3.one * 0.035f;
                var reticleCollider = reticle.GetComponent<Collider>();
                if (reticleCollider != null) Destroy(reticleCollider);
                reticle.GetComponent<Renderer>().material = pointerMaterial;
                reticle.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                controllerReticles[deviceId] = reticle;
            }

            float length = 8f;
            bool hitButton = false;
            if (Physics.Raycast(ray, out RaycastHit hit, 12f))
            {
                length = hit.distance;
                hitButton = hit.collider.GetComponent<ClickableWorldButton>() != null;
            }

            Vector3 endPoint = ray.origin + ray.direction * length;
            pointer.SetPosition(0, ray.origin);
            pointer.SetPosition(1, endPoint);

            if (controllerReticles.TryGetValue(deviceId, out GameObject aimReticle) && aimReticle != null)
            {
                aimReticle.transform.position = endPoint;
                aimReticle.transform.localScale = Vector3.one * (hitButton ? 0.055f : 0.028f);
                aimReticle.SetActive(hitButton);
            }
        }

        private void TryClick(Ray ray)
        {
            if (Physics.Raycast(ray, out RaycastHit hit, 12f))
            {
                var button = hit.collider.GetComponent<ClickableWorldButton>();
                if (button != null) button.Press();
            }
        }
    }
}
