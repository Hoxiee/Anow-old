using UnityEngine;

namespace Game.Scripts.Gameplay.Entity
{
    public class DummyBehaviour : MonoBehaviour, IDamageable
    {
        [SerializeField] private float hp = 500;
        
        public void ApplyDamage(int damage)
        {
            hp -= damage;
            
            hp = hp <= 0 ? 0 : hp;
            
            Debug.Log($"Dummy hp: <color=orange>{hp + damage} => {hp}</color> ({damage})");

            if (hp == 0)
                hp = 500;
        }
    }
}