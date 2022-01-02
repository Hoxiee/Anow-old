using Game.Scripts.Gameplay;

namespace Game.Scripts.Core.DataPack.Components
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
    }
}