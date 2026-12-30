using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace BlooketVRUnofficial
{
    /// <summary>
    /// Creates a ring of separate Fishing Frenzy docks and connects the match
    /// to one shared voice room. The multiplayer host must pass the same match
    /// ID to every client and assign each networked player to a dock slot.
    /// </summary>
    public sealed class FishingFrenzyVoiceRoom : MonoBehaviour
    {
        [Header("Dock layout")]
        [SerializeField, Min(2)] private int dockCount = 8;
        [SerializeField, Min(3f)] private float dockRadius = 7f;
        [SerializeField] private Vector2 dockSize = new Vector2(2.6f, 3.6f);
        [SerializeField] private float dockHeight = 0.25f;

        private readonly List<Transform> dockSpawns = new List<Transform>();
        private Material dockMaterial;
        private TextMesh statusLabel;
        private TextMesh controlsLabel;
        private bool matchStarted;

        public int DockCount { get { return dockSpawns.Count; } }

        private void Awake()
        {
            BuildDockCircle();
            CreateCenterSign();
        }

        private void OnEnable()
        {
            SubscribeToVoiceStatus();
        }

        private void OnDisable()
        {
            if (VivoxVoiceChatManager.Instance != null)
                VivoxVoiceChatManager.Instance.StatusChanged -= UpdateVoiceStatus;
        }

        /// <summary>
        /// Call when a Fishing Frenzy round starts. The matchId must come from
        /// the shared room/session service; do not generate a different ID on
        /// each player's device.
        /// </summary>
        public async Task<bool> BeginMatchAsync(string matchId, string displayName)
        {
            BuildDockCircle();
            CreateCenterSign();
            VivoxVoiceChatManager voice = GetOrCreateVoiceManager();
            if (voice == null)
            {
                UpdateVoiceStatus("Voice chat service could not be created.");
                return false;
            }

            voice.StatusChanged -= UpdateVoiceStatus;
            voice.StatusChanged += UpdateVoiceStatus;

            matchStarted = true;
            UpdateVoiceStatus("Connecting match voice...");
            return await voice.JoinFishingFrenzyAsync(matchId, displayName);
        }

        public async Task EndMatchAsync()
        {
            matchStarted = false;
            if (VivoxVoiceChatManager.Instance != null)
                await VivoxVoiceChatManager.Instance.LeaveMatchVoiceAsync();
            UpdateVoiceStatus("Fishing Frenzy match ended.");
        }

        public Transform GetDockSpawn(int playerSlot)
        {
            if (dockSpawns.Count == 0)
                BuildDockCircle();

            int safeSlot = Mathf.Abs(playerSlot) % dockSpawns.Count;
            return dockSpawns[safeSlot];
        }

        public void PlacePlayerAtDock(int playerSlot, Transform playerRoot)
        {
            if (playerRoot == null) return;

            Transform spawn = GetDockSpawn(playerSlot);
            playerRoot.SetPositionAndRotation(spawn.position, spawn.rotation);
        }

        private VivoxVoiceChatManager GetOrCreateVoiceManager()
        {
            if (VivoxVoiceChatManager.Instance != null)
                return VivoxVoiceChatManager.Instance;

            var managerObject = new GameObject("Blooket VR Voice Chat");
            return managerObject.AddComponent<VivoxVoiceChatManager>();
        }

        private void BuildDockCircle()
        {
            if (dockSpawns.Count > 0)
                return;

            if (dockMaterial == null)
            {
                Shader shader = Shader.Find("Standard");
                if (shader == null) shader = Shader.Find("Unlit/Color");
                dockMaterial = new Material(shader);
                dockMaterial.color = new Color(0.16f, 0.32f, 0.48f);
            }

            Vector3 center = transform.position;
            for (int i = 0; i < dockCount; i++)
            {
                float angle = (Mathf.PI * 2f * i / dockCount) - Mathf.PI * 0.5f;
                Vector3 outward = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                Vector3 dockPosition = center + outward * dockRadius;

                var dock = GameObject.CreatePrimitive(PrimitiveType.Cube);
                dock.name = "Fishing Frenzy Dock " + (i + 1);
                dock.transform.position = dockPosition + Vector3.down * (dockHeight * 0.5f);
                dock.transform.rotation = Quaternion.LookRotation(-outward, Vector3.up);
                dock.transform.localScale = new Vector3(dockSize.x, dockHeight, dockSize.y);
                dock.GetComponent<Renderer>().sharedMaterial = dockMaterial;
                dock.transform.SetParent(transform, true);

                var spawn = new GameObject("Player Spawn " + (i + 1));
                spawn.transform.SetParent(transform, true);
                spawn.transform.position = dockPosition + (-outward * 0.5f) + Vector3.up * 0.9f;
                spawn.transform.rotation = Quaternion.LookRotation(-outward, Vector3.up);
                dockSpawns.Add(spawn.transform);
            }
        }

        private void CreateCenterSign()
        {
            if (statusLabel != null) return;

            Vector3 center = transform.position + Vector3.up * 2.4f;
            var sign = new GameObject("Fishing Frenzy Voice Sign");
            sign.transform.SetParent(transform, true);
            sign.transform.position = center;

            statusLabel = sign.AddComponent<TextMesh>();
            statusLabel.text = "FISHING FRENZY";
            statusLabel.anchor = TextAnchor.MiddleCenter;
            statusLabel.alignment = TextAlignment.Center;
            statusLabel.characterSize = 0.12f;
            statusLabel.fontSize = 48;
            statusLabel.color = Color.white;
            statusLabel.font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            var subtitle = new GameObject("Voice Controls Sign");
            subtitle.transform.SetParent(transform, true);
            subtitle.transform.position = center + Vector3.down * 0.45f;
            controlsLabel = subtitle.AddComponent<TextMesh>();
            controlsLabel.text = "HOLD LEFT GRIP TO TALK | EVERYONE IN THIS MATCH CAN HEAR YOU";
            controlsLabel.anchor = TextAnchor.MiddleCenter;
            controlsLabel.alignment = TextAlignment.Center;
            controlsLabel.characterSize = 0.045f;
            controlsLabel.fontSize = 28;
            controlsLabel.color = new Color(0.45f, 0.95f, 0.85f);
            controlsLabel.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }

        private void SubscribeToVoiceStatus()
        {
            if (VivoxVoiceChatManager.Instance != null)
            {
                VivoxVoiceChatManager.Instance.StatusChanged -= UpdateVoiceStatus;
                VivoxVoiceChatManager.Instance.StatusChanged += UpdateVoiceStatus;
            }
        }

        private void UpdateVoiceStatus(string message)
        {
            if (statusLabel == null) return;
            statusLabel.text = (matchStarted ? "FISHING FRENZY" : "FISHING FRENZY")
                               + "\n" + message;
        }
    }
}
