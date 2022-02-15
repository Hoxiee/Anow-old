using System;
using Discord;
using Game.Scripts.Core.DataPack;
using UnityEngine;

namespace Game.Scripts.Core.DiscordIntegration
{
    public class DiscordBehaviour : MonoBehaviour
    {
        [SerializeField] private string state = string.Empty;
        [SerializeField] private string details = string.Empty;
        [SerializeField] private int party;
        [SerializeField] private int partySize;

        private DataPackStorageSO _dataPackStorage;
        private Discord.Discord _discord;

        private void Awake()
        {
            DontDestroyOnLoad(this);
        }

        private void Start()
        {
            _dataPackStorage = FindObjectOfType<DataPackLoader>().DataPackStorage;

            _discord = new Discord.Discord(931459073143103538, (ulong)CreateFlags.Default);

            // if (_discord.)
                OnUpdateActivity();
        }

        private void OnDestroy()
        {
            _discord.Dispose();
        }

        private void Update()
        {
            try
            {
                _discord.RunCallbacks();
            }
            catch
            {
                // ignored
            }
        }

        private void OnUpdateActivity()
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

        internal void SetState(RichPresenceState newState)
        {
            switch (newState)
            {
                case RichPresenceState.InMenu:
                    state = "In Menu";
                    break;
                case RichPresenceState.InGame:
                    state = "In Game";
                    break;
                case RichPresenceState.SelectsCharacter:
                    state = "Selects character";
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(newState), newState, null);
            }
            
            OnUpdateActivity();
        }

        internal void SetDetails(string newDetails)
        {
            details = newDetails;
            
            OnUpdateActivity();
        }

        internal enum RichPresenceState
        {
            InMenu,
            InGame,
            SelectsCharacter,
        }
    }
}