using Discord;
using Game.Scripts.Core.DataPack;
using Game.Scripts.Core.Settings;
using UnityEngine;

namespace Game.Scripts.Core.DiscordIntegration
{
    public class DiscordBehaviour : MonoBehaviour
    {
        [SerializeField] private string state = "In Menu";
        [SerializeField] private string details = string.Empty;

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

            OnUpdateActivity();
        }

        private void OnDestroy()
        {
            _discord.Dispose();
        }

        private void Update()
        {
            if (GameConfig.Settings.EnableDiscordRichPresence) _discord.RunCallbacks();
        }

        private void OnUpdateActivity()
        {
            var activityManager = _discord.GetActivityManager();

            activityManager.ClearActivity(res =>
            {
                if (res == Result.Ok)
                {
                    Debug.LogWarning("Activity has been cleared");
                }
            });
            
            if (GameConfig.Settings.EnableDiscordRichPresence == false)
            {
                _discord.Dispose();
                return;
            }

            var activity = new Activity
            {
                Name = "ABobao",
                State = state,
                Details = details,
                Assets =
                {
                    LargeImage = "mem",
                    LargeText = $"Anow {Application.version}",
                    SmallImage = "sakurawtf",
                    SmallText = _dataPackStorage.DataPacks.Count > 0
                        ? $"Loaded mods: {_dataPackStorage.DataPacks.Count}"
                        : $"Not loaded mods"
                },
                Instance = true,
            };

            activityManager.UpdateActivity(activity, res =>
            {
                Debug.Log(res == Result.Ok
                    ? "Discord UpdateActivity is Ok"
                    : "Discord UpdateActivity Error");
            });
        }

        internal void SetState(string newState)
        {
            state = newState;
            
            OnUpdateActivity();
        }

        internal void SetDetails(string newDetails)
        {
            details = newDetails;
            
            OnUpdateActivity();
        }

        internal enum DiscordRichStates
        {
            InMenu,
            InGame,
            SelectsCharacter,
        }
    }
}