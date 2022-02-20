using System.IO;
using Game.Scripts.Core.Settings;
using Game.Scripts.Core.Tools;
using UnityEngine;

namespace Game.Scripts.Core.DataPack
{
    public class DataPackLoader : MonoBehaviour
    {
        internal static DataPackLoader Instance { get; private set; }
        
        [SerializeField] private DataPackStorageSO dataPackStorage;

        public DataPackStorageSO DataPackStorage => dataPackStorage;

        private void Awake()
        {
            if (Instance == false)
            {
                Instance = this;
                DontDestroyOnLoad(Instance);
            }
            else
            {
                Destroy(this);
            }
        }

        public void InitDataPacks()
        {
            ClearDataPacks();
            
            if (!Directory.Exists(GameConfig.Settings.DataPackFolder))
            {
                Directory.CreateDirectory(GameConfig.Settings.DataPackFolder);
                return;
            }
            
            var dataPackDirectories = new DirectoryInfo(GameConfig.Settings.DataPackFolder).GetDirectories();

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
            var fullPackDir = Path.Combine(GameConfig.Settings.DataPackFolder, packDir);
            var packInfoPath = Path.Combine(fullPackDir, "packinfo.yaml");
            
            if (!File.Exists(packInfoPath))
                return;
            
            var packInfo = YamlDeserializer.TryDeserialize<DataPackInfo>(File.OpenText(packInfoPath));

            if (packInfo == null)
                return;

            if (string.IsNullOrEmpty(packInfo.Id) || string.IsNullOrEmpty(packInfo.Name) ||
                string.IsNullOrEmpty(packInfo.Version) || string.IsNullOrEmpty(packInfo.GameVersion))
            {
                return;
            }
            
            packInfo.Init(packDir);
            dataPackStorage.AddPack(packInfo);
        }
    }
}