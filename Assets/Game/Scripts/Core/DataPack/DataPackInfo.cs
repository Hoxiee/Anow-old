using System.Collections.Generic;
using System.IO;
using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.Core.Settings;
using Game.Scripts.Core.Tools;
using UnityEngine;
using YamlDotNet.Serialization;

namespace Game.Scripts.Core.DataPack
{
    [System.Serializable]
    public class DataPackInfo
    {
        #region GENERAL FIELDS
        [field: SerializeField] internal string Name { get; private set; }
        [field: SerializeField] internal string Version { get; private set; }
        [field: SerializeField] internal string GameVersion { get; private set; }
        [field: SerializeField] internal string Author { get; private set; }
        [field: SerializeField] internal string AuthorLink { get; private set; }
        [field: SerializeField] internal string Description { get; private set; }
        [field: SerializeField] [YamlIgnore] internal Sprite Icon { get; private set; }
        #endregion
        
        #region COMPONENT FIELDS AND PROPERTIES
        [Space]
        [SerializeField] private List<CharacterComponent> characters;
        [SerializeField] private List<CompanionComponent> companions;
        [SerializeField] private List<WeaponPartComponent> weaponParts;
        [SerializeField] private List<EnemyComponent> enemies;
        [SerializeField] private List<ItemComponent> items;

        internal List<CharacterComponent> Characters => characters;
        internal List<CompanionComponent> Companions => companions;
        internal List<WeaponPartComponent> WeaponParts => weaponParts;
        internal List<EnemyComponent> Enemies => enemies;
        internal List<ItemComponent> Items => items;

        #endregion
        
        #region ADDITIONALY FIELDS
        [field: Space]
        [field: SerializeField]
        public string DataPackFolderName { get; private set; }

        [YamlMember(Alias = "icon")]
        public string DataPackIconPath { get; private set; }

        [field: SerializeField]
        [YamlMember(Alias = "components")]
        public ComponentPathsData ComponentPaths = new ComponentPathsData();
        
        [field: SerializeField]
        public List<string> NotLoadedComponentPaths = new List<string>();
        #endregion

        internal void Init(string path)
        {
            DataPackFolderName = path;
            
            if (!string.IsNullOrEmpty(DataPackIconPath))
                Icon = SpriteLoader.TryLoadSprite(
                    Path.Combine(GameConfig.DataPackFolder, DataPackFolderName, DataPackIconPath),
                    FilterMode.Bilinear);
            
            var loader = new ComponentLoader(DataPackFolderName, ref NotLoadedComponentPaths);

            characters = loader.LoadComponents<CharacterComponent>(ComponentPaths.Characters);
            companions = loader.LoadComponents<CompanionComponent>(ComponentPaths.Companions);
            weaponParts = loader.LoadComponents<WeaponPartComponent>(ComponentPaths.WeaponParts);
            enemies = loader.LoadComponents<EnemyComponent>(ComponentPaths.Enemies);
            items = loader.LoadComponents<ItemComponent>(ComponentPaths.Items);
        }

        [System.Serializable]
        public class ComponentPathsData
        {
            [field: SerializeField] public List<string> Characters { get; private set; }
            [field: SerializeField] public List<string> Companions { get; private set; }
            [field: SerializeField] public List<string> WeaponParts { get; private set; }
            [field: SerializeField] public List<string> Enemies { get; private set; }
            [field: SerializeField] public List<string> Items { get; private set; }
        }
    }
}