using UnityEngine;

namespace Game.Scripts.Gameplay.Entity
{
    public class DummyBehaviour : MonoBehaviour, IDamageable
    {
        [SerializeField] private float hp = 500;
        
        public void ApplyDamage(int damage, bool isCritical = false)
        {
            var cachedHp = hp;
            
            hp -= damage;
            hp = hp <= 0 ? 0 : hp;

            Debug.Log(isCritical
                ? $"Dummy hp: <color=red>{cachedHp} => {hp}</color> (crit: {damage})"
                : $"Dummy hp: <color=orange>{cachedHp} => {hp}</color> ({damage})");

            if (hp == 0)
            {
                hp = 500;
            }
        }
    }
}