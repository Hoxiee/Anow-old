namespace Game.Scripts.Core.Mods.Components
{
    [System.Serializable]
    public class ItemComponent : BasicComponent
    {
        public ItemData Data;

        [System.Serializable]
        public class ItemData
        {
            public ItemType Type = ItemType.Collectible;
            public Rare Rare = Rare.Common;
            public int? Cost;
            public bool CanDrop = true;
        }
        
        public enum ItemType
        {
            Craft,
            Quest,
            Consumable,
            Collectible
        }
    }
}