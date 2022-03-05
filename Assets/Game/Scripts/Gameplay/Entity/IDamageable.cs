namespace Game.Scripts.Gameplay.Entity
{
    public interface IDamageable
    {
        public void ApplyDamage(int damage, bool isCritical = false);
    }
}