using System.Threading.Tasks;
using UnityEngine;

namespace BlooketVRUnofficial
{
    /// <summary>
    /// Shared voice-session hook for every game mode. Add this component to a
    /// networked match controller and call BeginAsync after the authoritative
    /// lobby assigns the match ID. Every client in the room must receive the
    /// exact same mode ID and unique match ID from the backend.
    /// </summary>
    public sealed class MatchVoiceSession : MonoBehaviour
    {
        [SerializeField] private string modeId = "quiz-rush";

        private bool joined;

        public string ModeId => modeId;
        public bool IsJoined => joined;

        public async Task<bool> BeginAsync(string sharedMatchId, string playerDisplayName)
        {
            VivoxVoiceChatManager voice = GetOrCreateVoiceManager();
            if (voice == null)
                return false;

            joined = await voice.JoinMatchVoiceAsync(modeId, sharedMatchId, playerDisplayName);
            return joined;
        }

        public async Task EndAsync()
        {
            joined = false;
            if (VivoxVoiceChatManager.Instance != null)
                await VivoxVoiceChatManager.Instance.LeaveMatchVoiceAsync();
        }

        public void SetModeId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return;

            modeId = value.Trim();
        }

        private static VivoxVoiceChatManager GetOrCreateVoiceManager()
        {
            if (VivoxVoiceChatManager.Instance != null)
                return VivoxVoiceChatManager.Instance;

            var managerObject = new GameObject("Blooket VR Unofficial Voice Chat");
            return managerObject.AddComponent<VivoxVoiceChatManager>();
        }

        private async void OnDestroy()
        {
            if (joined && VivoxVoiceChatManager.Instance != null)
                await VivoxVoiceChatManager.Instance.LeaveMatchVoiceAsync();
        }
    }
}
