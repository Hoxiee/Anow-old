using System.IO;
using Game.Scripts.Core.Settings;
using Game.Scripts.Core.Tools;
using UnityEngine;

namespace Game.Scripts.Core.Mods
{
    public class ModLoader : MonoBehaviour
    {
        private static ModLoader _instance;

        [SerializeField] private bool loadMods = true;
        [Space]
        [SerializeField] private ModStorageSO modStorage;

        public static ModStorageSO ModStorage { get; private set; }

        private void Awake()
        {
            if (_instance == false)
            {
                _instance = this;
                transform.SetParent(null);
                DontDestroyOnLoad(_instance);
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            ModStorage = modStorage;
            
            ClearMods();
            InitMods();
        }

        private void OnDestroy()
        {
            ClearMods();
        }

        private void InitMods()
        {
            if (loadMods == false) return;
            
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

        private static void ClearMods()
        {
            ModStorage.Clear();
        }

        private static void TryLoadMod(string modDirectory)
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
            ModStorage.AddMod(modInfo);
        }
    }
}