using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Scripts.Core.Settings;
using Game.Scripts.Core.Tools;
using UnityEngine;

namespace Game.Scripts.Core.Mods
{
    internal class ComponentLoader
    {
        private readonly string _modPath;
        private readonly List<ModInfo.LoadingException> _notLoaded;
        
        internal ComponentLoader(string modPath, ref List<ModInfo.LoadingException> notLoaded)
        {
            _modPath = modPath;
            _notLoaded = notLoaded;
        }
        
        internal List<T> LoadComponents<T>(string modId, List<string> componentPathList)
            where T : BasicComponent
        {
            var components = new List<T>();
            
            if (componentPathList == null) return components;

            componentPathList = componentPathList.Distinct().ToList();

            foreach (var componentPath in componentPathList)
            {
                var yamlFilePath =
                    Path.Combine(GameConfig.ModFolder, _modPath, "Components", componentPath);

                if (!File.Exists(yamlFilePath))
                {
                    _notLoaded.Add(new ModInfo.LoadingException(
                        componentPath,
                        $"Not found yaml file at the specified path"));
                    continue;
                }

                var deserialized = YamlDeserializer.TryDeserialize<T>(File.OpenText(yamlFilePath));

                if (deserialized == null)
                {
                    _notLoaded.Add(new ModInfo.LoadingException(
                        componentPath,
                        $"Deserialization error"));
                    continue;
                }

                deserialized.Init(
                    modId, 
                    Path.Combine(GameConfig.ModFolder, _modPath), 
                    Path.GetDirectoryName(componentPath) ?? string.Empty);
                
                if (deserialized.IsLoaded == false && deserialized.NotLoadedInfo != null)
                {
                    _notLoaded.Add(deserialized.NotLoadedInfo);
                    continue;
                }

                components.Add(deserialized);
            }

            return components;
        }
    }
}