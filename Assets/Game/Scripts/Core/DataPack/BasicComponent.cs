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
        [field: SerializeField] [YamlIgnore] public Sprite Icon { get; private set; }
        [field: SerializeField] public float Framerate = 5;
        
        public Dictionary<string, AnimationInfo> Animations = new Dictionary<string, AnimationInfo>();
        public Dictionary<string, Dictionary<string, string>> Localization = new Dictionary<string, Dictionary<string, string>>();

        [field: SerializeField] [YamlMember(Alias = "icon")]
        public string IconPath;

        internal virtual void Init(string componentPath)
        {
            if (componentPath != null && IconPath != null)
                Icon = SpriteLoader.TryLoadSprite(Path.Combine(componentPath, IconPath));

            if (Animations is null) return;
            
            foreach (var keyValuePair in Animations)
            {
                if (string.IsNullOrEmpty(componentPath)) return;
            
                keyValuePair.Value.Init(keyValuePair.Key, componentPath);
            }
        }

        internal string GetLocalizedString(string key)
        {
            if (Localization.Count == 0) return string.Empty;
            
            return Localization.ContainsKey(GameConfig.Language)
                   && Localization[GameConfig.Language].ContainsKey(key)
                ? Localization[GameConfig.Language][key]
                : Localization.ContainsKey(GameConfig.DefaultLanguage)
                  && Localization[GameConfig.DefaultLanguage].ContainsKey(key)
                ? Localization[GameConfig.DefaultLanguage][key]
                : "null";
        }
    }
}