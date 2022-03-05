namespace Game.Scripts.Core.Mods.Components
{
    [System.Serializable]
    public class EnemyComponent : BasicComponent
    {
        public EnemyData Data;
        
        [System.Serializable]
        public class EnemyData
        {
            public int Hp = 100;
            public Rare Rare = Rare.Common;
            public EnemyAttackType AttackType = EnemyAttackType.Melee;
            public float Speed = 1.0f;
        }
        
        public enum EnemyAttackType
        {
            Melee,
            Range,
            Combined
        }
    }
}