using System.IO;
using Game.Scripts.Core.Settings;
using Game.Scripts.Core.Tools;
using UnityEngine;

namespace Game.Scripts.Core.Mods
{
    public class ModLoader : MonoBehaviour
    {
        internal static ModLoader Instance { get; private set; }

        [SerializeField] private bool loadMods = true;
        [Space]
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
                Destroy(gameObject);
                return;
            }

            ClearMods();
            InitMods();
        }

        private void OnDestroy()
        {
            ClearMods();
        }

        private void InitMods()
        {
            if (loadMods)
            {

                if (!Directory.Exists(GameConfig.ModFolder))
                {
                    Directory.CreateDirectory(GameConfig.ModFolder);
                    return; // TODO: Make auto-downloading base mod
                }

                var modDirectories = new DirectoryInfo(GameConfig.ModFolder).GetDirectories();

                foreach (var modDirectory in modDirectories)
                {
                    TryLoadMod(modDirectory.Name);
                }
            }
        }

        private void ClearMods()
        {
            modStorage.Clear();
        }

        private void TryLoadMod(string modDirectory)
        {
            var modInfoPath = Path.Combine(GameConfig.ModFolder, modDirectory, "modinfo.yaml");
            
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
            
            modInfo.Init(modDirectory);
            modStorage.AddMod(modInfo);
        }
        
        private enum ModType
        {
            All,
            OnlyBase,
        }
    }
}