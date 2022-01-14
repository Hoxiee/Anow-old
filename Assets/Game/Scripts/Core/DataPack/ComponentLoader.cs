using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Scripts.Core.Settings;
using Game.Scripts.Core.Tools;

namespace Game.Scripts.Core.DataPack
{
    internal class ComponentLoader
    {
        private readonly string _dataPackPath;
        private readonly List<DataPackInfo.NotLoadedComponentInfo> _notLoaded;
        
        internal ComponentLoader(string dataPackPath, ref List<DataPackInfo.NotLoadedComponentInfo> notLoaded)
        {
            _dataPackPath = dataPackPath;
            _notLoaded = notLoaded;
        }
        
        internal List<T> LoadComponents<T>(string dataPackId, List<string> componentPathList)
            where T : BasicComponent
        {
            var components = new List<T>();
            
            if (componentPathList == null) return components;

            componentPathList = componentPathList.Distinct().ToList();

            foreach (var componentPath in componentPathList)
            {
                var yamlFilePath =
                    Path.Combine(GameConfig.Settings.DataPackFolder, _dataPackPath, componentPath);

                if (!File.Exists(yamlFilePath))
                {
                    _notLoaded.Add(
                        new DataPackInfo.NotLoadedComponentInfo(
                            componentPath, $"Not found yaml file at the specified path"));
                    continue;
                }

                var deserialized = YamlDeserializer.TryDeserialize<T>(File.OpenText(yamlFilePath));

                if (deserialized == null)
                {
                    _notLoaded.Add(
                        new DataPackInfo.NotLoadedComponentInfo(
                            componentPath, $"Deserialization error"));
                    continue;
                }

                deserialized.Init(
                    dataPackId, _dataPackPath, Path.GetDirectoryName(componentPath) ?? string.Empty);
                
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