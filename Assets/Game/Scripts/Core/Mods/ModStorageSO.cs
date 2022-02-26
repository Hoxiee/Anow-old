using System.Collections.Generic;
using System.Linq;
using Game.Scripts.Core.Mods.Components;
using UnityEngine;

namespace Game.Scripts.Core.Mods
{
    [CreateAssetMenu(menuName = "Anow/Mods/ModStorage", fileName = "ModStorage", order = 0)]
    public class ModStorageSO : ScriptableObject
    {
        [SerializeField] private List<ModInfo> mods = new List<ModInfo>();

        internal List<ModInfo> Mods => mods;
        internal List<CharacterComponent> AllCharacters => mods.SelectMany(x => x.Characters).ToList();
        internal List<EnemyComponent> AllEnemies => mods.SelectMany(x => x.Enemies).ToList();
        internal List<WeaponPartComponent> AllWeaponParts => mods.SelectMany(x => x.WeaponParts).ToList();
        internal List<ItemComponent> AllItems => mods.SelectMany(x => x.Items).ToList();
        internal List<CompanionComponent> AllCompanions => mods.SelectMany(x => x.Companions).ToList();

        // TODO: Refactor this shit
        #region COMPONENTS GET METHODS
        internal CharacterComponent GetCharacterById(string id)
        {
            return AllCharacters.Find(x => x.Id == id);
        }
        
        internal EnemyComponent GetEnemyById(string id)
        {
            return AllEnemies.Find(x => x.Id == id);
        }

        internal WeaponPartComponent GetWeaponPartById(string id, WeaponPartType type)
        {
            return AllWeaponParts.Find(component => component.Id == id && component.Type == type);
        }

        internal ItemComponent GetItemById(string id)
        {
            return AllItems.Find(component => component.Id == id);
        }

        internal CompanionComponent GetCompanionById(string id)
        {
            return AllCompanions.Find(component => component.Id == id);
        }
        #endregion
        
        internal void AddMod(ModInfo packInfo)
        {
            mods.Add(packInfo);
        }
        
        internal void Clear()
        {
            mods.Clear();
        }
    }
}