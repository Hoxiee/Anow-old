using System.Collections.Generic;
using System.IO;
using Game.Scripts.Core.Mods.Components;
using Game.Scripts.Core.Settings;
using Game.Scripts.Core.Tools;
using UnityEngine;
using UnityEngine.UI;
using YamlDotNet.Serialization;

namespace Game.Scripts.Core.Mods
{
    [System.Serializable]
    public class ModInfo
    {
        #region GENERAL FIELDS
        [field: SerializeField] internal string Id { get; private set; }
        [field: SerializeField] internal string Name { get; private set; }
        [field: SerializeField] internal string Version { get; private set; }
        [field: SerializeField] internal string GameVersion { get; private set; }
        [field: SerializeField] internal string Author { get; private set; }
        [field: SerializeField] internal string AuthorLink { get; private set; }
        [field: SerializeField] internal string Description { get; private set; }
        [field: SerializeField] [YamlIgnore] internal Sprite Icon { get; private set; }
        [field: SerializeField] internal List<Sprite> Images { get; private set; } = new List<Sprite>();
        #endregion

        #region COMPONENT FIELDS AND PROPERTIES
        [Space]
        [SerializeField] private List<CharacterComponent> characters;
        [SerializeField] private List<CompanionComponent> companions;
        [SerializeField] private List<EnemyComponent> enemies;
        [SerializeField] private List<ItemComponent> items;
        [SerializeField] private List<WeaponPartComponent> weaponParts;

        internal List<CharacterComponent> Characters => characters;
        internal List<CompanionComponent> Companions => companions;
        internal List<EnemyComponent> Enemies => enemies;
        internal List<ItemComponent> Items => items;
        internal List<WeaponPartComponent> WeaponParts => weaponParts;
        #endregion
        
        #region ADDITIONALY FIELDS
        [field: Space]
        [field: SerializeField]
        public string ModFolderName { get; private set; }

        [YamlMember(Alias = "icon")]
        public string ModIconPath { get; private set; }

        [field: SerializeField]
        [YamlMember(Alias = "components")]
        public ComponentPathsData ComponentPaths = new ComponentPathsData();
        
        [field: SerializeField]
        public List<LoadingException> NotLoadedComponents = new List<LoadingException>();
        #endregion

        internal void Init(string path)
        {
            ModFolderName = path;
            
            if (!string.IsNullOrEmpty(ModIconPath))
            {
                Icon = SpriteLoader.TryLoadSprite(
                    Path.Combine(GameConfig.Settings.ModFolder, ModFolderName, ModIconPath),
                    FilterMode.Bilinear);
            }

            if (Directory.Exists(Path.Combine(GameConfig.Settings.ModFolder, ModFolderName, "Images")))
            {
                var images = Directory.GetFiles(
                    Path.Combine(GameConfig.Settings.ModFolder, ModFolderName, "Images"),
                    "*.png");
                if (images.Length > 0)
                {
                    foreach (var image in images)
                    {
                        Images.Add(SpriteLoader.TryLoadSprite(image, FilterMode.Bilinear));
                    }
                }
            }

            var loader = new ComponentLoader(ModFolderName, ref NotLoadedComponents);

            characters = loader.LoadComponents<CharacterComponent>(Id, ComponentPaths.Characters);
            companions = loader.LoadComponents<CompanionComponent>(Id, ComponentPaths.Companions);
            enemies = loader.LoadComponents<EnemyComponent>(Id, ComponentPaths.Enemies);
            items = loader.LoadComponents<ItemComponent>(Id, ComponentPaths.Items);
            weaponParts = loader.LoadComponents<WeaponPartComponent>(Id, ComponentPaths.WeaponParts);
        }

        [System.Serializable]
        public class ComponentPathsData
        {
            [field: SerializeField] public List<string> Characters { get; private set; }
            [field: SerializeField] public List<string> Companions { get; private set; }
            [field: SerializeField] public List<string> Enemies { get; private set; }
            [field: SerializeField] public List<string> Items { get; private set; }
            [field: SerializeField] public List<string> WeaponParts { get; private set; }
        }

        [System.Serializable]
        public class LoadingException
        {
            [field: SerializeField] public string Path;
            [field: SerializeField] public string Description;

            public LoadingException(string path, string description)
            {
                Path = path;
                Description = description;
            }
        }
    }
}