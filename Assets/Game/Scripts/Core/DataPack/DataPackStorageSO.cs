using System;
using System.Collections.Generic;
using System.Linq;
using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.Gameplay;
using UnityEngine;

namespace Game.Scripts.Core.DataPack
{
    [CreateAssetMenu(menuName = "Game/DataPack/DataPackStorage", fileName = "DataPackStorage", order = 0)]
    public class DataPackStorageSO : ScriptableObject
    {
        [SerializeField] private List<DataPackInfo> dataPacks = new List<DataPackInfo>();

        internal List<DataPackInfo> DataPacks => dataPacks;
        internal List<CharacterComponent> AllCharacters => dataPacks.SelectMany(x => x.Characters).ToList();
        internal List<EnemyComponent> AllEnemies => dataPacks.SelectMany(x => x.Enemies).ToList();
        internal List<WeaponPartComponent> AllWeaponParts => dataPacks.SelectMany(x => x.WeaponParts).ToList();
        internal List<ItemComponent> AllItems => dataPacks.SelectMany(x => x.Items).ToList();
        internal List<CompanionComponent> AllCompanions => dataPacks.SelectMany(x => x.Companions).ToList();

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

        internal CompanionComponent GetNpcById(string id)
        {
            return AllCompanions.Find(component => component.Id == id);
        }
        #endregion
        
        internal void AddPack(DataPackInfo packInfo)
        {
            dataPacks.Add(packInfo);
        }
        
        internal void Clear()
        {
            dataPacks.Clear();
        }
    }
}