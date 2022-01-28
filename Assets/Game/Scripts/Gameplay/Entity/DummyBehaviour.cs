using UnityEngine;

namespace Game.Scripts.Gameplay.Entity
{
    public class DummyBehaviour : MonoBehaviour, IDamageable
    {
        [SerializeField] private float hp = 500;
        
        public void ApplyDamage(float damage)
        {
            hp -= damage;

            Debug.Log($"Dummy hp: <color=orange>{hp + damage} => {hp}</color> ({damage})");

            if (hp <= 0) hp = 500;
        }
    }
}