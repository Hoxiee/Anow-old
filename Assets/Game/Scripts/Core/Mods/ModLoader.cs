using System.IO;
using Game.Scripts.Core.Settings;
using Game.Scripts.Core.Tools;
using UnityEngine;

namespace Game.Scripts.Core.Mods
{
    public class ModLoader : MonoBehaviour
    {
        internal static ModLoader Instance { get; private set; }
        
        [SerializeField] private ModStorageSO modStorage;

        public ModStorageSO ModStorage => modStorage;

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

        public void InitMods()
        {
            ClearMods();
            
            if (!Directory.Exists(GameConfig.Settings.ModFolder))
            {
                Directory.CreateDirectory(GameConfig.Settings.ModFolder);
                return;
            }
            
            var modDirectories = new DirectoryInfo(GameConfig.Settings.ModFolder).GetDirectories();

            foreach (var modDirectory in modDirectories)
            {
                TryLoadMod(modDirectory.Name);
            }
        }

        public void ClearMods()
        {
            modStorage.Clear();
        }

        private void TryLoadMod(string modDir)
        {
            var fullModDirection = Path.Combine(GameConfig.Settings.ModFolder, modDir);
            var modInfoPath = Path.Combine(fullModDirection, "modinfo.yaml");
            
            if (!File.Exists(modInfoPath))
                return;
            
            var modInfo = YamlDeserializer.TryDeserialize<ModInfo>(File.OpenText(modInfoPath));

            if (modInfo == null)
                return;

            if (string.IsNullOrEmpty(modInfo.Id) || string.IsNullOrEmpty(modInfo.Name) ||
                string.IsNullOrEmpty(modInfo.Version) || string.IsNullOrEmpty(modInfo.GameVersion))
            {
                return;
            }
            
            modInfo.Init(modDir);
            modStorage.AddMod(modInfo);
        }
    }
}