using System.Collections.Generic;
using System.IO;
using Game.Scripts.Core.Settings;
using Game.Scripts.Core.Tools;

namespace Game.Scripts.Core.DataPack
{
    internal class ComponentLoader
    {
        private readonly string _dataPackPath;
        private readonly List<string> _notLoaded;
        
        internal ComponentLoader(string dataPackPath, ref List<string> notLoaded)
        {
            _dataPackPath = dataPackPath;
            _notLoaded = notLoaded;
        }
        
        internal List<T> LoadComponents<T>(IReadOnlyCollection<string> componentPathList)
            where T : BasicComponent
        {
            var components = new List<T>();
            
            if (componentPathList == null) return components;

            foreach (var componentPath in componentPathList)
            {
                var yamlFilePath =
                    Path.Combine(GameConfig.DataPackFolder, _dataPackPath, componentPath);

                // ! ERROR HANDLING (component.yaml existence)
                if (!File.Exists(yamlFilePath))
                {
                    _notLoaded.Add(componentPath);
                    continue;
                }

                var deserialized = YamlDeserializer.TryDeserialize<T>(File.OpenText(yamlFilePath));

                // ! ERROR HANDLING (deserialization error)
                if (deserialized == null)
                {
                    _notLoaded.Add(componentPath);
                    continue;
                }

                if (deserialized.Id.Length < 3 && deserialized.Id.Length > 48)
                {
                    _notLoaded.Add(componentPath);
                    continue;
                }

                deserialized.Init(Path.Combine(
                    GameConfig.DataPackFolder,
                    _dataPackPath,
                    Path.GetDirectoryName(componentPath) ?? string.Empty));
                
                if (deserialized.IsLoaded == false)
                {
                    _notLoaded.Add(componentPath);
                    continue;
                }

                components.Add(deserialized);
            }

            return components;
        }
    }
}