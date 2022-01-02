using System.IO;
using Game.Scripts.Core.Settings;
using Game.Scripts.Core.Tools;
using UnityEngine;

namespace Game.Scripts.Core.DataPack
{
    public class DataPackLoaderBehaviour : MonoBehaviour
    {
        [SerializeField] private DataPackStorageSO dataPackStorage;

        public DataPackStorageSO DataPackStorage => dataPackStorage;

        public void InitDataPacks()
        {
            // TODO: After make archiving system. After reload datapacks, check hash sum to check for changes and reload needed datapack.
            ClearDataPacks();
            
            // ! Create DataPack folder if non-existence.
            if (!Directory.Exists(GameConfig.DataPackFolder))
            {
                Directory.CreateDirectory(GameConfig.DataPackFolder);
                return;
            }
            
            var dataPackDirectories = new DirectoryInfo(GameConfig.DataPackFolder).GetDirectories();

            foreach (var dir in dataPackDirectories)
            {
                TryLoadDataPack(dir.Name);
            }
        }

        public void ClearDataPacks()
        {
            dataPackStorage.Clear();
        }

        private void TryLoadDataPack(string packDir)
        {
            var fullPackDir = Path.Combine(GameConfig.DataPackFolder, packDir);
            var packInfoPath = Path.Combine(fullPackDir, "packinfo.yaml");
            
            // ! ERROR HANDLING (packinfo.yaml existence)
            if (!File.Exists(packInfoPath))
                return;
            
            var packInfo = YamlDeserializer.TryDeserialize<DataPackInfo>(File.OpenText(packInfoPath));

            // ! ERROR HANDLING (deserialization error)
            if (packInfo == null)
                return;

            if (string.IsNullOrEmpty(packInfo.Name) 
                && string.IsNullOrEmpty(packInfo.Version)
                && string.IsNullOrEmpty(packInfo.GameVersion)) 
                return;
            
            packInfo.Init(packDir);
            dataPackStorage.AddPack(packInfo);
        }
    }
}