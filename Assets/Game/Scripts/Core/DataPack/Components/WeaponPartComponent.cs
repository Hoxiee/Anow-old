namespace Game.Scripts.Core.DataPack.Components
{
    [System.Serializable]
    public class WeaponPartComponent : BasicComponent
    {
        public WeaponPartType Type;
        public WeaponPartData Data;
    }

    [System.Serializable]
    public class WeaponPartData
    {
        public Rare Rare;
    }
}