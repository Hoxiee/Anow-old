using UnityEngine;

namespace Game.Scripts.Gameplay.Entity
{
    public class DummyBehaviour : MonoBehaviour, IDamageable
    {
        [SerializeField] private float hp = 500;
        
        public void ApplyDamage(float damage)
        {
            hp -= damage;

            Debug.LogWarning($"Dummy hp: <color=orange>{hp}</color>");

            if (hp <= 0) hp = 500;
        }
    }
}