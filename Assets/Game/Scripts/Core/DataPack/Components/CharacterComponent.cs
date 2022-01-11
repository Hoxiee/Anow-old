using System.Collections.Generic;
using System.ComponentModel;
using Game.Scripts.Core.Animator;
using Game.Scripts.Gameplay;
using UnityEngine;

namespace Game.Scripts.Core.DataPack.Components
{
    [System.Serializable]
    public class CharacterComponent : BasicComponent
    {
        public CharacterData Data;
        public CharacterAttack Attack;
        public CharacterObtaining Obtaining = new CharacterObtaining();
        public CharacterVisual Visual = new CharacterVisual();

        [System.Serializable]
        public class CharacterData
        {
            public int Hp = 5;
            public int Def;
            public float DefRegen = 3f;
            public float Speed = 1f;
            public CharacterDash Dash = new CharacterDash();
        }

        [System.Serializable]
        public class CharacterAttack
        {
            public WeaponType Weapon;
            public float Damage = 5f;
            public int Chain = 3;
            public float ChainCooldown = 1f;
        }

        [System.Serializable]
        public class CharacterDash
        {
            public CharacterDashType Type = CharacterDashType.None;
            public int Count = 3;
            public float Length = 6f;
            public float Cooldown = 0.5f;
            public float Regen = 3f;
        }

        [System.Serializable]
        public class CharacterObtaining
        {
            public CharacterObtainingType Method = CharacterObtainingType.FreeForStart;
            
            // recruitment
            public CurrencyType Currency = CurrencyType.Gold;
            public int Cost = int.MaxValue;
            
            // salvation
            public Rare Rare = Rare.Common;
            public float Chance = 0.5f;
            
            // summon
            public List<Material> Materials = new List<Material>();
            public int PortalLevel = 1;
        }

        [System.Serializable]
        public class CharacterVisual
        {
            public TrailType Trail = TrailType.None;
            
            // color
            public Color Color = Color.white;
        }

        [System.Serializable]
        public class Material
        {
            public string Id;
            public int Count = 1;
        }
    }
}