using System;
using System.Text.RegularExpressions;
using Discord;
using Game.Scripts.Core.DataPack;
using Game.Scripts.Core.Settings;
using UnityEngine;

namespace Game.Scripts.Core.DiscordIntegration
{
    public class DiscordBehaviour : MonoBehaviour
    {
        [SerializeField] private string state = string.Empty;
        [SerializeField] private string details = string.Empty;
        [Space]
        [SerializeField] private int party;
        [SerializeField] private int partySize;

        private DataPackStorageSO _dataPackStorage;
        private Discord.Discord _discord;

        private float _timer;

        private void Awake()
        {
            DontDestroyOnLoad(this);
        }

        private void Start()
        {
            _dataPackStorage = FindObjectOfType<DataPackLoader>().DataPackStorage;

            CreateDiscord();
        }

        private void OnDestroy()
        {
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
                UpdateActivity();

                return true;
            }
            catch
            {
                return false;
            }
        }

        private void UpdateActivity()
        {
            var activityManager = _discord.GetActivityManager();

            var activity = new Activity
            {
                State = state,
                Details = details,
                Assets =
                {
                    LargeImage = "mem",
                    LargeText = $"Anow {Application.version}",
                    SmallImage = "sakurawtf",
                    SmallText = _dataPackStorage.DataPacks.Count > 0
                        ? $"Loaded mods: {_dataPackStorage.DataPacks.Count}"
                        : "Not loaded mods"
                },
                Timestamps =
                {
                    Start = DateTimeOffset.Now.ToUnixTimeSeconds()
                },
                Instance = true
            };

            activityManager.UpdateActivity(activity, res =>
            {
                if (res == Result.Ok) {}
            });
        }

        internal void SetState(string newState)
        {
            state = newState;
            
            UpdateActivity();
        }

        internal void SetDetails(string newDetails)
        {
            details = newDetails;
            
            UpdateActivity();
        }
    }
}