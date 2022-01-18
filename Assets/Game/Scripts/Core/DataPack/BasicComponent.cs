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
        [field: SerializeField] public string Id;
        [field: SerializeField] public string DataPackId; 
        [field: SerializeField] [YamlIgnore] public Sprite Icon { get; protected set; }
        [field: SerializeField] public float Framerate;
        
        public Dictionary<string, AnimationInfo> Animations = new Dictionary<string, AnimationInfo>();
        public Dictionary<string, Dictionary<string, string>> Localization = new Dictionary<string, Dictionary<string, string>>();

        [field: SerializeField] [YamlMember(Alias = "icon")]
        public string IconPath;

        internal bool IsLoaded = true;
        internal DataPackInfo.LoadingException NotLoadedInfo;

        internal virtual void Init(string dataPackId, string dataPackPath, string componentPath)
        {
            DataPackId = dataPackId;

            var absComponentPath = Path.Combine(GameConfig.Settings.DataPackFolder, dataPackPath, componentPath);

            if (Id.Length < 3 || Id.Length > 48)
            {
                NotLoaded(componentPath, $"ID out of range");
                return;
            }

            if (IconPath != null)
            {
                Icon = SpriteLoader.TryLoadSprite(Path.Combine(absComponentPath, IconPath));
            }

            Framerate = Framerate < 5 || Framerate > 14 ? 5f : Framerate;

            if (Framerate < 5 || Framerate > 14)
            {
                NotLoaded(componentPath, $"Framerate is incorrect, must be 5-14");
                return;
            }
            
            if (Animations != null)
            {
                var zeroAnimationKeys = new List<string>();
                
                foreach (var keyValuePair in Animations)
                {
                    if (keyValuePair.Value == null)
                    {
                        zeroAnimationKeys.Add(keyValuePair.Key);
                        continue;
                    }
                    
                    keyValuePair.Value.Init(keyValuePair.Key, absComponentPath);
                    
                    if (keyValuePair.Value.Frames.Count < 1)
                        zeroAnimationKeys.Add(keyValuePair.Key);
                }

                foreach (var animationKey in zeroAnimationKeys)
                {
                    Animations.Remove(animationKey);
                }
            }
        }

        internal string GetLocalizedString(string key)
        {
            return Localization.ContainsKey(GameConfig.Settings.Language)
                   && Localization[GameConfig.Settings.Language].ContainsKey(key)
                ? Localization[GameConfig.Settings.Language][key]
                : Localization.ContainsKey(GameConfig.DefaultLanguage)
                  && Localization[GameConfig.DefaultLanguage].ContainsKey(key)
                ? Localization[GameConfig.DefaultLanguage][key]
                : $"{DataPackId}:{Id}";
        }

        internal void NotLoaded(string path, string description)
        {
            IsLoaded = false;
            NotLoadedInfo = new DataPackInfo.LoadingException(path, description);
        }
    }
}