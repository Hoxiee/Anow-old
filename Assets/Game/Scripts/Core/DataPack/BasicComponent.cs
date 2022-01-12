using System.Collections.Generic;
using System.IO;
using Game.Scripts.Core.Settings;
using Game.Scripts.Core.Tools;
using UnityEngine;
using YamlDotNet.Serialization;
using AnimationInfo = Game.Scripts.Core.Animator.AnimationInfo;

namespace Game.Scripts.Core.DataPack
{
    [System.Serializable]
    public abstract class BasicComponent
    {
        [field: SerializeField] public string Id;
        [field: SerializeField] [YamlIgnore] public Sprite Icon { get; protected set; }
        [field: SerializeField] public float Framerate;
        
        public Dictionary<string, AnimationInfo> Animations = new Dictionary<string, AnimationInfo>();
        public Dictionary<string, Dictionary<string, string>> Localization = new Dictionary<string, Dictionary<string, string>>();

        [field: SerializeField] [YamlMember(Alias = "icon")]
        public string IconPath;

        internal bool IsLoaded = true;

        internal virtual void Init(string componentPath)
        {
            if (Id.Length < 3 && Id.Length > 48) return;

            if (componentPath != null && IconPath != null)
            {
                Icon = SpriteLoader.TryLoadSprite(Path.Combine(componentPath, IconPath));
            }

            Framerate = Framerate < 5 || Framerate > 30 ? 5f : Framerate;

            if (Animations != null)
            {
                foreach (var keyValuePair in Animations)
                {
                    if (!string.IsNullOrEmpty(componentPath))
                        keyValuePair.Value.Init(keyValuePair.Key, componentPath);
                }
            }
        }

        internal void NotLoaded()
        {
            IsLoaded = false;
        }

        internal string GetLocalizedString(string key)
        {
            return Localization.ContainsKey(GameConfig.Language)
                   && Localization[GameConfig.Language].ContainsKey(key)
                ? Localization[GameConfig.Language][key]
                : Localization.ContainsKey(GameConfig.DefaultLanguage)
                  && Localization[GameConfig.DefaultLanguage].ContainsKey(key)
                ? Localization[GameConfig.DefaultLanguage][key]
                : Id;
        }
    }
}