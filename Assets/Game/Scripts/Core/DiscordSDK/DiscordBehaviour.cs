using System;
using Discord;
using Game.Scripts.Core.Mods;
using Game.Scripts.Core.Settings;
using UnityEngine;

namespace Game.Scripts.Core.DiscordSDK
{
    public class DiscordBehaviour : MonoBehaviour
    {
#if UNITY_STANDALONE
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

        private long _timeStart;
        
        private Discord.Discord _discord;
        private ActivityManager _activityManager;
        private LobbyManager _lobbyManager;

        private Lobby _lobby;

        private void Awake()
        {
            if (Instance == false)
            {
                Instance = this;
                DontDestroyOnLoad(Instance);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            _timeStart = DateTimeOffset.Now.ToUnixTimeSeconds();

            OnDiscordStatusUpdated();
            
            GameConfig.Settings.DiscordRPUpdated += OnDiscordStatusUpdated;
        }

        private void OnDestroy()
        {
            GameConfig.Settings.DiscordRPUpdated += OnDiscordStatusUpdated;

            _discord?.Dispose();
        }
        
        public static void SetState(string value)
        {
            Instance.state = value;
            
            Instance.UpdateActivity();
        }

        public static void SetDetails(string value)
        {
            Instance.details = value;
            
            Instance.UpdateActivity();
        }

        private void CreateClient()
        {
            try
            {
                Instance._discord = new Discord.Discord(long.Parse(Instance.clientID), (ulong) CreateFlags.NoRequireDiscord);
                
                Instance._activityManager = Instance._discord.GetActivityManager();
                Instance._lobbyManager = Instance._discord.GetLobbyManager();
                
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
                State = Instance.state,
                Details = Instance.details,
                Party =
                {
                    Id = "Test Party",
                    Size =
                    {
                        CurrentSize = Instance.party,
                        MaxSize = Instance.partySize
                    }
                },
                Secrets =
                {
                    Join = "Test Join",
                    Match = "Test Match"
                },
                Assets =
                {
                    LargeImage = Instance.largeImage,
                    LargeText = $"Anow v{Application.version}",
                    SmallImage = Instance.smallImage,
                    SmallText = ModLoader.Instance.ModStorage.Mods.Count > 0
                        ? $"Loaded mods: {ModLoader.Instance.ModStorage.Mods.Count}"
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
                Instance._discord.RunCallbacks();
            }
            catch
            {
                Instance.Invoke(nameof(CreateClient), Instance.discordCheckRate);
            }
        }

        private static void OnDiscordStatusUpdated()
        {
            if (GameConfig.Settings.DiscordRichPresence)
            {
                Instance.InvokeRepeating(nameof(DiscordRun), 0, Instance.repeatRate);
            }
            else
            {
                Instance.CancelInvoke(nameof(DiscordRun));
                
                if (Instance._discord == null) return;
                
                Instance._discord.Dispose();
                Instance._discord = null;
            }
        }
#else
        private void Awake()
        {
            Destroy(gameObject);
        }
#endif
    }
}