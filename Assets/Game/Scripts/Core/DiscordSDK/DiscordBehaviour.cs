using System;
using Discord;
using Game.Scripts.Core.DataPack;
using Game.Scripts.Core.Settings;
using UnityEditor;
using UnityEngine;

namespace Game.Scripts.Core.DiscordSDK
{
    public class DiscordBehaviour : MonoBehaviour
    {
        internal static DiscordBehaviour Instance { get; private set; }
        
        [Header("General")]
        [SerializeField] private string state;
        [SerializeField] private string details;
        [SerializeField] private string largeImage;
        [SerializeField] private string smallImage;

        [Header("Lobby")]
        [SerializeField] private int party;
        [SerializeField] private int partySize;
        
        [Header("Config")]
        [SerializeField] private float repeatRate = 1;
        [SerializeField] private float discordCheckRate = 2;
        
        [Header("Discord")]
        [SerializeField] private string clientID = "931459073143103538";

        private DataPackStorageSO _dataPackStorage;
        private long _timeStart;
        
        private Discord.Discord _discord;
        private ActivityManager _activityManager;
        private LobbyManager _lobbyManager;

        private Lobby _lobby;

#if UNITY_STANDALONE
        private void Awake()
        {
            if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android)
            {
                Destroy(this);
                return;
            }
            
            if (Instance == false)
            {
                Instance = this;
                DontDestroyOnLoad(Instance);
            }
            else
            {
                Destroy(this);
            }
        }

        private void Start()
        {
            _dataPackStorage = FindObjectOfType<DataPackLoader>().DataPackStorage;

            _timeStart = DateTimeOffset.Now.ToUnixTimeSeconds();

            OnDiscordStatusUpdated();
            
            GameConfig.Settings.DiscordRichPresenceUpdated += OnDiscordStatusUpdated;
        }

        private void OnDestroy()
        {
            GameConfig.Settings.DiscordRichPresenceUpdated += OnDiscordStatusUpdated;

            _discord?.Dispose();
        }
#else
        private void Awake()
        {
            Destroy(this);
        }
#endif
        
        public void SetState(string value)
        {
            state = value;
            
            UpdateActivity();
        }

        public void SetDetails(string value)
        {
            details = value;
            
            UpdateActivity();
        }

        private void CreateClient()
        {
            try
            {
                _discord = new Discord.Discord(long.Parse(clientID), (ulong) CreateFlags.NoRequireDiscord);
                
                _activityManager = _discord.GetActivityManager();
                _lobbyManager = _discord.GetLobbyManager();
                
                UpdateActivity();
            }
            catch
            {
                // ignored
            }
        }

        private void UpdateActivity()
        {
            var activity = new Activity
            {
                State = state,
                Details = details,
                Party =
                {
                    Id = "Test Party",
                    Size =
                    {
                        CurrentSize = party,
                        MaxSize = partySize
                    }
                },
                Secrets =
                {
                    Join = "Test Join",
                    Match = "Test Match"
                },
                Assets =
                {
                    LargeImage = largeImage,
                    LargeText = $"Anow v{Application.version}",
                    SmallImage = smallImage,
                    SmallText = _dataPackStorage.DataPacks.Count > 0
                        ? $"Loaded mods: {_dataPackStorage.DataPacks.Count}"
                        : "Not loaded mods"
                },
                Timestamps =
                {
                    Start = _timeStart
                },
                Instance = true
            };
            
            _activityManager.UpdateActivity(activity, result => {});
        }

        private void DiscordRun()
        {
            try
            {
                _discord.RunCallbacks();
            }
            catch
            {
                Invoke(nameof(CreateClient), discordCheckRate);
            }
        }
        
        private void OnDiscordStatusUpdated()
        {
            if (GameConfig.Settings.DiscordRichPresence)
            {
                InvokeRepeating(nameof(DiscordRun), 0, repeatRate);
            }
            else
            {
                CancelInvoke(nameof(DiscordRun));
                
                if (_discord == null) return;
                
                _discord.Dispose();
                _discord = null;
            }
        }
    }
}