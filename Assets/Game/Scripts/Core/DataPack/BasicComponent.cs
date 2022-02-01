using System.Collections.Generic;
using System.IO;
using System.Linq;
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
        public string Id;
        public string DataPackId;
        [YamlIgnore] public Sprite Icon { get; private set; }

        public Dictionary<string, AnimationInfo> Animations = new Dictionary<string, AnimationInfo>();
        public Dictionary<string, Dictionary<string, string>> Localization;

        [YamlMember(Alias = "icon")]
        public string IconPath;

        internal bool IsLoaded = true;
        internal DataPackInfo.LoadingException NotLoadedInfo;

        internal virtual void Init(string dataPackId, string dataPackPath, string componentPath)
        {
            DataPackId = dataPackId;

            Localization ??= new Dictionary<string, Dictionary<string, string>>();

            var absComponentPath = Path.Combine(GameConfig.Settings.DataPackFolder, dataPackPath, componentPath);

            if (Id.Length < 3 || Id.Length > 48)
            {
                NotLoaded(componentPath, "ID length out of range");
                return;
            }

            if (string.IsNullOrEmpty(IconPath) == false)
            {
                Icon = SpriteLoader.TryLoadSprite(Path.Combine(absComponentPath, IconPath));
            }

            if (Animations != null)
            {
                var zeroAnimationKeys = new List<string>();
                
                foreach (var animationKeyValue in Animations)
                {
                    if (animationKeyValue.Value == null)
                    {
                        zeroAnimationKeys.Add(animationKeyValue.Key);
                        continue;
                    }
                    
                    animationKeyValue.Value.Init(animationKeyValue.Key, absComponentPath);
                    
                    if (animationKeyValue.Value.Frames.Count <= 0)
                        zeroAnimationKeys.Add(animationKeyValue.Key);

                    if (animationKeyValue.Value.Framerate < 5 || animationKeyValue.Value.Framerate > 14)
                    {
                        NotLoaded(componentPath, $"Animation \"{animationKeyValue.Value.Name}\" framerate is incorrect, must be from 5 to 14");
                    }
                }

                foreach (var animationKey in zeroAnimationKeys)
                {
                    Animations.Remove(animationKey);
                }
            }
        }

        internal string GetLocalizedString(string key)
        {
            if (Localization.ContainsKey(GameConfig.Settings.Language))
            {
                if (Localization[GameConfig.Settings.Language].ContainsKey(key))
                {
                    return Localization[GameConfig.Settings.Language][key];
                }
            }
            else if (Localization.ContainsKey(GameConfig.DefaultLanguage))
            {
                if (Localization[GameConfig.DefaultLanguage].ContainsKey(key))
                {
                    return Localization[GameConfig.DefaultLanguage][key];
                }
            }
            else if (Localization.FirstOrDefault().Value != null && Localization.First().Value.ContainsKey(key))
            {
                return Localization.First().Value[key];
            }
            
            return $"key:{key}";
        }

        internal void NotLoaded(string path, string description)
        {
            IsLoaded = false;
            NotLoadedInfo = new DataPackInfo.LoadingException(path, description);
        }
    }
}