using System.Collections.Generic;
using Game.Scripts.Core.Animator;
using Game.Scripts.Core.Settings;
using Game.Scripts.Gameplay;

namespace Game.Scripts.Core.DataPack.Components
{
    [System.Serializable]
    public class CharacterComponent : BasicComponent
    {
        public CharacterData Data;
        public CharacterAttack Attack;
        public CharacterObtaining Obtaining;
        public CharacterVisual Visual;

        [System.Serializable]
        public class CharacterData
        {
            public int Hp = 5;
            public int Def = 5;
            public float DefRegen;
            public float Speed = 1.0f;
            public CharacterDashType DashType = CharacterDashType.None;
            public int DashCount = 2;
            public float DashLength = 4f;
            public float DashCooldown = 5f;
        }

        [System.Serializable]
        public class CharacterAttack
        {
            public WeaponType Weapon;
            public float Damage = 5;
            public int Chain = 3;
            public float ChainCooldown = 1.0f;
        }

        [System.Serializable]
        public class CharacterObtaining
        {
            public CharacterObtainingType Method;
            
            // recruitment
            public CurrencyType Currency;
            public int Cost;
            
            // salvation
            public Rare Rare = Rare.Common;
            public float Chance = 0.5f;
            
            // summon
            public List<Material> Materials;
            public int PortalLevel = 1;
        }

        [System.Serializable]
        public class CharacterVisual
        {
            public TrailType Trail = TrailType.None;
            
            // color
            public string Color = "FFFFFF";
        }

        [System.Serializable]
        public class Material
        {
            public string Id;
            public int Count = 1;
        }
    }
}