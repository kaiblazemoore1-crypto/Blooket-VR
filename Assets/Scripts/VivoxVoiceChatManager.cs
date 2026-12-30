using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.XR;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Vivox;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

namespace BlooketVRUnofficial
{
    /// <summary>
    /// Match-scoped Vivox voice chat shared by every game mode. Each live match
    /// gets one non-positional group channel, so everyone in the match can hear
    /// everyone else regardless of map, dock, team, or position.
    /// The microphone starts muted. Hold the left controller grip to talk.
    /// </summary>
    public sealed class VivoxVoiceChatManager : MonoBehaviour
    {
        public static VivoxVoiceChatManager Instance { get; private set; }

        public event Action<string> StatusChanged;
        public event Action<int> ParticipantCountChanged;

        private readonly List<VivoxParticipant> participants = new List<VivoxParticipant>();
        private readonly HashSet<VivoxParticipant> locallyMutedParticipants =
            new HashSet<VivoxParticipant>();

        private string currentChannel;
        private string requestedChannel;
        private string localDisplayName = "Player";
        private string status = "Voice chat not connected";
        private bool isLoggedIn;
        private bool eventsSubscribed;
        private bool pushToTalkHeld;
        private bool localMuted = true;
        private bool muteAllOtherPlayers;

        private TaskCompletionSource<bool> joinCompletion;
        private TaskCompletionSource<bool> loginCompletion;

        public string Status { get { return status; } }
        public bool IsLoggedIn { get { return isLoggedIn; } }
        public bool IsInVoiceChannel { get { return !string.IsNullOrEmpty(currentChannel); } }
        public bool IsMicrophoneMuted { get { return localMuted; } }
        public int ParticipantCount
        {
            get
            {
                int remoteCount = participants.Count(participant => participant != null && !participant.IsSelf);
                return remoteCount + (IsInVoiceChannel ? 1 : 0);
            }
        }
        public IReadOnlyList<VivoxParticipant> Participants { get { return participants.AsReadOnly(); } }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            UnsubscribeVivoxEvents();
            if (Instance == this)
                Instance = null;
        }

        private void Update()
        {
            if (!IsInVoiceChannel || !isLoggedIn)
                return;

            bool held = ReadPushToTalkInput();
            if (held == pushToTalkHeld)
                return;

            pushToTalkHeld = held;
            SetMicrophoneMuted(!held);
            SetStatus(held
                ? "MIC LIVE - release left grip to mute"
                : "MIC MUTED - hold left grip to talk");
        }

        /// <summary>
        /// Joins the shared voice room for any game mode. The multiplayer
        /// backend must supply the same unique matchId and modeId to every
        /// client in this match. Audio is intentionally non-positional.
        /// </summary>
        public async Task<bool> JoinMatchVoiceAsync(string modeId, string matchId, string displayName)
        {
            if (string.IsNullOrWhiteSpace(matchId))
            {
                SetStatus("Voice chat needs a valid match ID.");
                return false;
            }

            localDisplayName = CleanDisplayName(displayName);
            string channelName;

            try
            {
                channelName = MakeMatchChannelName(modeId, matchId);
            }
            catch (Exception exception)
            {
                SetStatus(exception.Message);
                return false;
            }

            if (currentChannel == channelName)
            {
                SetStatus("Connected. Hold left grip to talk to everyone in this match.");
                return true;
            }

            try
            {
                SetStatus("Requesting microphone permission...");
                bool permissionGranted = await RequestMicrophonePermissionAsync();
                if (!permissionGranted)
                {
                    SetStatus("Microphone permission was not granted. Voice chat is off.");
                    return false;
                }

                SetStatus("Connecting to voice service...");
                await EnsureVivoxReadyAsync();

                if (!string.IsNullOrEmpty(currentChannel))
                    await LeaveCurrentChannelAsync();

                requestedChannel = channelName;
                joinCompletion = new TaskCompletionSource<bool>();

                SetMicrophoneMuted(true);
                SetStatus("Joining " + CleanModeId(modeId) + " voice room...");

                // Non-positional group audio is intentional: all players in
                // every game mode can speak to and hear everyone in the match.
                await VivoxService.Instance.JoinGroupChannelAsync(
                    channelName,
                    ChatCapability.AudioOnly);

                Task timeout = Task.Delay(TimeSpan.FromSeconds(20));
                Task completed = await Task.WhenAny(joinCompletion.Task, timeout);
                if (completed == timeout)
                    throw new TimeoutException("Timed out joining the match voice room.");

                return await joinCompletion.Task;
            }
            catch (Exception exception)
            {
                Debug.LogError("Blooket VR Unofficial voice chat: " + exception);
                requestedChannel = null;
                joinCompletion?.TrySetResult(false);
                SetMicrophoneMuted(true);
                SetStatus("Voice chat unavailable: " + exception.Message);
                return false;
            }
        }

        /// <summary>Compatibility wrapper for the Fishing Frenzy dock scene.</summary>
        public Task<bool> JoinFishingFrenzyAsync(string matchId, string displayName)
        {
            return JoinMatchVoiceAsync("fishing-frenzy", matchId, displayName);
        }

        public async Task LeaveMatchVoiceAsync()
        {
            SetMicrophoneMuted(true);
            pushToTalkHeld = false;
            await LeaveCurrentChannelAsync();
            SetStatus("Left match voice chat.");
        }

        public void SetMicrophoneMuted(bool muted)
        {
            localMuted = muted;
            if (!isLoggedIn || !VivoxService.Instance.IsInitialized)
                return;

            try
            {
                if (muted)
                    VivoxService.Instance.MuteInputDevice();
                else
                    VivoxService.Instance.UnmuteInputDevice();

                localMuted = VivoxService.Instance.IsInputDeviceMuted;
            }
            catch (Exception exception)
            {
                localMuted = true;
                Debug.LogWarning("Could not change Vivox microphone state: " + exception.Message);
            }
        }

        /// <summary>Mute every other person locally (you stop hearing them).</summary>
        public void MuteAllOtherPlayers()
        {
            muteAllOtherPlayers = true;
            foreach (VivoxParticipant participant in participants)
            {
                if (participant == null || participant.IsSelf) continue;
                participant.MutePlayerLocally();
                locallyMutedParticipants.Add(participant);
            }
            SetStatus("Other players muted locally.");
        }

        public void UnmuteAllOtherPlayers()
        {
            muteAllOtherPlayers = false;
            foreach (VivoxParticipant participant in participants)
            {
                if (participant == null || participant.IsSelf) continue;
                participant.UnmutePlayerLocally();
            }
            locallyMutedParticipants.Clear();
            SetStatus("Other players unmuted.");
        }

        public void ToggleParticipantMute(VivoxParticipant participant)
        {
            if (participant == null || participant.IsSelf) return;

            if (locallyMutedParticipants.Contains(participant))
            {
                participant.UnmutePlayerLocally();
                locallyMutedParticipants.Remove(participant);
            }
            else
            {
                participant.MutePlayerLocally();
                locallyMutedParticipants.Add(participant);
            }
        }

        /// <summary>
        /// Blocks a participant for this player across Vivox communications.
        /// Call from a confirmed player roster UI after the player chooses Block.
        /// </summary>
        public async Task<bool> BlockParticipantAsync(VivoxParticipant participant)
        {
            if (participant == null || participant.IsSelf || string.IsNullOrEmpty(participant.PlayerId))
                return false;

            try
            {
                await VivoxService.Instance.BlockPlayerAsync(participant.PlayerId);
                locallyMutedParticipants.Add(participant);
                SetStatus("Player blocked for this account.");
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Could not block voice participant: " + exception.Message);
                SetStatus("Could not block that player.");
                return false;
            }
        }

        public async Task<bool> UnblockPlayerAsync(string playerId)
        {
            if (string.IsNullOrWhiteSpace(playerId))
                return false;

            try
            {
                await VivoxService.Instance.UnblockPlayerAsync(playerId);
                locallyMutedParticipants.RemoveWhere(p => p == null || p.PlayerId == playerId);
                SetStatus("Player unblocked for this account.");
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Could not unblock voice participant: " + exception.Message);
                SetStatus("Could not unblock that player.");
                return false;
            }
        }

        private async Task EnsureVivoxReadyAsync()
        {
            if (UnityServices.State != ServicesInitializationState.Initialized)
                await UnityServices.InitializeAsync();

            if (!AuthenticationService.Instance.IsSignedIn)
                await AuthenticationService.Instance.SignInAnonymouslyAsync();

            if (!VivoxService.Instance.IsInitialized)
                await VivoxService.Instance.InitializeAsync();

            // Subscribe before login: Vivox reports the accepted login through
            // LoggedIn, not merely through the completion of the request call.
            SubscribeVivoxEvents();

            if (!VivoxService.Instance.IsLoggedIn)
            {
                loginCompletion = new TaskCompletionSource<bool>();
                await VivoxService.Instance.LoginAsync(new LoginOptions
                {
                    DisplayName = localDisplayName,
                    EnableTTS = false
                });

                Task timeout = Task.Delay(TimeSpan.FromSeconds(20));
                Task completed = await Task.WhenAny(loginCompletion.Task, timeout);
                if (completed == timeout || !await loginCompletion.Task)
                    throw new TimeoutException("Timed out waiting for Vivox login confirmation.");
            }

            isLoggedIn = VivoxService.Instance.IsLoggedIn;
            if (!isLoggedIn)
                throw new InvalidOperationException("Vivox login was not confirmed.");

            SetMicrophoneMuted(true);
        }

        private void SubscribeVivoxEvents()
        {
            if (eventsSubscribed) return;

            VivoxService.Instance.LoggedIn += OnLoggedIn;
            VivoxService.Instance.LoggedOut += OnLoggedOut;
            VivoxService.Instance.ChannelJoined += OnChannelJoined;
            VivoxService.Instance.ChannelLeft += OnChannelLeft;
            VivoxService.Instance.ParticipantAddedToChannel += OnParticipantAdded;
            VivoxService.Instance.ParticipantRemovedFromChannel += OnParticipantRemoved;
            eventsSubscribed = true;
        }

        private void UnsubscribeVivoxEvents()
        {
            if (!eventsSubscribed) return;
            if (VivoxService.Instance != null && VivoxService.Instance.IsInitialized)
            {
                VivoxService.Instance.LoggedIn -= OnLoggedIn;
                VivoxService.Instance.LoggedOut -= OnLoggedOut;
                VivoxService.Instance.ChannelJoined -= OnChannelJoined;
                VivoxService.Instance.ChannelLeft -= OnChannelLeft;
                VivoxService.Instance.ParticipantAddedToChannel -= OnParticipantAdded;
                VivoxService.Instance.ParticipantRemovedFromChannel -= OnParticipantRemoved;
            }
            eventsSubscribed = false;
        }

        private void OnLoggedIn()
        {
            isLoggedIn = true;
            SetMicrophoneMuted(true);
            loginCompletion?.TrySetResult(true);
            SetStatus("Voice service signed in.");
        }

        private void OnLoggedOut()
        {
            isLoggedIn = false;
            loginCompletion?.TrySetResult(false);
            currentChannel = null;
            requestedChannel = null;
            participants.Clear();
            locallyMutedParticipants.Clear();
            ParticipantCountChanged?.Invoke(0);
            SetStatus("Voice service signed out.");
        }

        private void OnChannelJoined(string channelName)
        {
            if (!string.Equals(channelName, requestedChannel, StringComparison.Ordinal))
                return;

            currentChannel = channelName;
            requestedChannel = null;
            SetMicrophoneMuted(true);
            joinCompletion?.TrySetResult(true);
            SetStatus("VOICE CONNECTED - hold left grip to talk");
            ParticipantCountChanged?.Invoke(ParticipantCount);
        }

        private void OnChannelLeft(string channelName)
        {
            if (!string.Equals(channelName, currentChannel, StringComparison.Ordinal) &&
                !string.Equals(channelName, requestedChannel, StringComparison.Ordinal))
                return;

            currentChannel = null;
            requestedChannel = null;
            pushToTalkHeld = false;
            SetMicrophoneMuted(true);
            participants.Clear();
            locallyMutedParticipants.Clear();
            joinCompletion?.TrySetResult(false);
            ParticipantCountChanged?.Invoke(0);
            SetStatus("Disconnected from match voice.");
        }

        private void OnParticipantAdded(VivoxParticipant participant)
        {
            if (participant == null || participants.Contains(participant))
                return;

            participants.Add(participant);
            if (muteAllOtherPlayers && !participant.IsSelf)
            {
                participant.MutePlayerLocally();
                locallyMutedParticipants.Add(participant);
            }
            ParticipantCountChanged?.Invoke(ParticipantCount);
        }

        private void OnParticipantRemoved(VivoxParticipant participant)
        {
            if (participant == null) return;

            participants.Remove(participant);
            locallyMutedParticipants.Remove(participant);
            ParticipantCountChanged?.Invoke(ParticipantCount);
        }

        private async Task LeaveCurrentChannelAsync()
        {
            string channelToLeave = currentChannel ?? requestedChannel;
            if (string.IsNullOrEmpty(channelToLeave))
                return;

            requestedChannel = null;
            if (isLoggedIn && VivoxService.Instance.IsInitialized)
                await VivoxService.Instance.LeaveChannelAsync(channelToLeave);

            currentChannel = null;
            participants.Clear();
            locallyMutedParticipants.Clear();
            ParticipantCountChanged?.Invoke(0);
        }

        private bool ReadPushToTalkInput()
        {
#if UNITY_EDITOR
            if (Input.GetKey(KeyCode.V))
                return true;
#endif
            InputDevice leftController = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            if (!leftController.isValid)
                return false;

            if (leftController.TryGetFeatureValue(CommonUsages.gripButton, out bool gripPressed))
                return gripPressed;

            return leftController.TryGetFeatureValue(CommonUsages.grip, out float gripValue)
                   && gripValue >= 0.65f;
        }

        private async Task<bool> RequestMicrophonePermissionAsync()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            bool microphoneGranted = await RequestAndroidPermissionAsync(Permission.Microphone);
            if (!microphoneGranted)
                return false;

            // Android 12+ also needs BLUETOOTH_CONNECT at runtime for
            // Bluetooth audio device support. Voice still only transmits after
            // the microphone permission above has been granted.
            int androidApi = 0;
            using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
                androidApi = version.GetStatic<int>("SDK_INT");

            if (androidApi >= 31)
            {
                bool bluetoothGranted =
                    await RequestAndroidPermissionAsync("android.permission.BLUETOOTH_CONNECT");
                if (!bluetoothGranted)
                    Debug.LogWarning("Bluetooth audio permission was not granted; non-Bluetooth voice may still work.");
            }

            return true;
#else
            return true;
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private async Task<bool> RequestAndroidPermissionAsync(string permissionName)
        {
            if (!Permission.HasUserAuthorizedPermission(permissionName))
            {
                Permission.RequestUserPermission(permissionName);
                float start = Time.realtimeSinceStartup;
                while (!Permission.HasUserAuthorizedPermission(permissionName) &&
                       Time.realtimeSinceStartup - start < 30f)
                {
                    await Task.Delay(250);
                }
            }

            return Permission.HasUserAuthorizedPermission(permissionName);
        }
#endif

        private static string MakeMatchChannelName(string modeId, string matchId)
        {
            string safeMode = CleanModeId(modeId);
            string safeMatch = new string(matchId
                .ToLowerInvariant()
                .Where(character => (character >= 'a' && character <= 'z') ||
                                    (character >= '0' && character <= '9'))
                .Take(40)
                .ToArray());

            if (safeMatch.Length < 12)
                throw new ArgumentException(
                    "The match ID must be a unique session identifier with at least 12 letters or digits.",
                    nameof(matchId));

            return "bvr-" + safeMode + "-" + safeMatch;
        }

        private static string CleanModeId(string value)
        {
            string safe = new string((value ?? "game")
                .ToLowerInvariant()
                .Where(character => (character >= 'a' && character <= 'z') ||
                                    (character >= '0' && character <= '9') ||
                                    character == '-')
                .Take(18)
                .ToArray());

            return string.IsNullOrEmpty(safe) ? "game" : safe;
        }

        private static string CleanDisplayName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "Player";

            string cleaned = new string(value.Where(c => !char.IsControl(c)).ToArray()).Trim();
            if (cleaned.Length > 32)
                cleaned = cleaned.Substring(0, 32);
            return string.IsNullOrEmpty(cleaned) ? "Player" : cleaned;
        }

        private void SetStatus(string value)
        {
            status = value;
            StatusChanged?.Invoke(status);
        }
    }
}
