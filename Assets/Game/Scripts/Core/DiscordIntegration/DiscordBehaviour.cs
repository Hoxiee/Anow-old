using System;
using Discord;
using Game.Scripts.Core.DataPack;
using Game.Scripts.Core.Settings;
using UnityEngine;

namespace Game.Scripts.Core.DiscordIntegration
{
    public class DiscordBehaviour : MonoBehaviour
    {
        [SerializeField] private int party;
        [SerializeField] private int partySize;

        private DataPackStorageSO _dataPackStorage;
        private Discord.Discord _discord;
        private Activity _activity;

        private float _timer;

        private void Awake()
        {
            DontDestroyOnLoad(this);
        }

        private void Start()
        {
            _dataPackStorage = FindObjectOfType<DataPackLoader>().DataPackStorage;

            GameConfig.Settings.DiscordRichPresenceUpdated += OnDiscordUpdated;

            CreateDiscord();
        }
        
        private void OnDestroy()
        {
            GameConfig.Settings.DiscordRichPresenceUpdated -= OnDiscordUpdated;
            
            try
            {
                _discord.Dispose();
            }
            catch
            {
                // ignored
            }
        }

        private void Update()
        {
            if (GameConfig.Settings.DiscordRichPresence == false) return;

            if (_timer <= 0 || (_timer -= Time.deltaTime) <= 0)
            {
                try
                {
                    _discord.RunCallbacks();
                }
                catch
                {
                    _timer = CreateDiscord() ? 0 : 2;
                }
            }
        }

        private bool CreateDiscord()
        {
            try
            {
                _discord = new Discord.Discord(931459073143103538, (ulong) CreateFlags.NoRequireDiscord);
                CreateActivity("", "");
                UpdateActivity();

                return true;
            }
            catch
            {
                return false;
            }
        }

        private void CreateActivity(string state, string details)
        {
            _activity = new Activity
            {
                State = state,
                Details = details,
                Assets =
                {
                    LargeImage = "mem",
                    LargeText = $"Anow v{Application.version}",
                    SmallImage = "sakurawtf",
                    SmallText = _dataPackStorage.DataPacks.Count > 0
                        ? $"Loaded mods: {_dataPackStorage.DataPacks.Count}"
                        : "Not loaded mods"
                },
                Timestamps =
                {
                    Start = DateTimeOffset.Now.ToUnixTimeSeconds()
                },
                Instance = false
            };
        }

        private void UpdateActivity(string state = "", string details = "")
        {
            if (_discord == null)
            {
                if (CreateDiscord() == false) return;
            }
            
            var activityManager = _discord.GetActivityManager();

            _activity.State = state;
            _activity.Details = details;

            activityManager.UpdateActivity(_activity, res =>
            {
                if (res == Result.Ok) {}
            });
        }

        public void SetState(string newState)
        {
            UpdateActivity(state: newState);
        }

        public void SetDetails(string newDetails)
        {
            UpdateActivity(details: newDetails);
        }

        private void OnDiscordUpdated()
        {
            if (GameConfig.Settings.DiscordRichPresence)
            {
                UpdateActivity();
            }
            else
            {
                try
                {
                    _discord.Dispose();
                    _discord = null;
                }
                catch
                {
                    Debug.Log("Error");
                    // ignored
                }
            }
        }
    }
}