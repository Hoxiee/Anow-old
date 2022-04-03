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
        private static DiscordBehaviour _instance;
        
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
            if (_instance == false)
            {
                _instance = this;
                transform.SetParent(null);
                DontDestroyOnLoad(_instance);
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
            _instance.state = value;
            
            _instance.UpdateActivity();
        }

        public static void SetDetails(string value)
        {
            _instance.details = value;
            
            _instance.UpdateActivity();
        }

        private void CreateClient()
        {
            try
            {
                _instance._discord = new Discord.Discord(long.Parse(_instance.clientID), (ulong) CreateFlags.NoRequireDiscord);
                
                _instance._activityManager = _instance._discord.GetActivityManager();
                _instance._lobbyManager = _instance._discord.GetLobbyManager();
                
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
                State = _instance.state,
                Details = _instance.details,
                Party =
                {
                    Id = "Test Party",
                    Size =
                    {
                        CurrentSize = _instance.party,
                        MaxSize = _instance.partySize
                    }
                },
                Secrets =
                {
                    Join = "Test Join",
                    Match = "Test Match"
                },
                Assets =
                {
                    LargeImage = _instance.largeImage,
                    LargeText = $"Anow v{Application.version}",
                    SmallImage = _instance.smallImage,
                    SmallText = ModLoader.ModStorage.Mods.Count > 0
                        ? $"Loaded mods: {ModLoader.ModStorage.Mods.Count}"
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
                _instance._discord.RunCallbacks();
            }
            catch
            {
                _instance.Invoke(nameof(CreateClient), _instance.discordCheckRate);
            }
        }

        private static void OnDiscordStatusUpdated()
        {
            if (GameConfig.Settings.DiscordRichPresence)
            {
                _instance.InvokeRepeating(nameof(DiscordRun), 0, _instance.repeatRate);
            }
            else
            {
                _instance.CancelInvoke(nameof(DiscordRun));
                
                if (_instance._discord == null) return;
                
                _instance._discord.Dispose();
                _instance._discord = null;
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