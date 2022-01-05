namespace Game.Scripts.Gameplay
{
    // TODO: Move to another folder and files
    public enum Rare
    {
        Common,
        Rare,
        Epic,
        Legendary
    }

    public enum CurrencyType
    {
        Gold,
    }

    public enum ItemType
    {
        Craft,
        Quest,
        Consumable,
        Collectible
    }

    public enum WeaponType
    {
        Gauntlet,
        Sword,
        Spear,
        Staff,
    }
    
    public enum WeaponPartType
    {
        SwordHandle,
        SwordBlade,
    }
    
    public enum EnemyAttackType
    {
        Melee,
        Range,
        Combined
    }

    public enum CharacterObtainingType
    {
        Recruitment,
        Salvation,
        Summon
    }

    public enum CharacterDashType
    {
        Dash,
        DashWithDamage,
        Teleportation,
    }
}