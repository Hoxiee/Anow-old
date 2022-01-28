using System.Collections.Generic;
using Game.Scripts.Gameplay.Entity;
using UnityEngine;

namespace Game.Scripts.Gameplay.Player.Character
{
    public class AttackBehaviour : MonoBehaviour
    {
        [SerializeField] private BoxCollider2D triggerCollider;

        private readonly List<GameObject> _targets = new List<GameObject>();

        internal void Attack(int damage)
        {
            for (var i = 0; i < _targets.Count; i++)
            {
                _targets[i].GetComponent<IDamageable>().ApplyDamage(damage);
            }
        }
        
        internal void UpdateTrigger(Vector2 trigger, Vector2 offset, float rotation)
        {
            triggerCollider.size = trigger;
            triggerCollider.transform.localPosition = offset;
            triggerCollider.transform.localEulerAngles = new Vector3(0, 0, rotation);
        }

        private void OnTriggerEnter2D(Collider2D col)
        {
            if (!col.TryGetComponent<IDamageable>(out _)) return;

            if (_targets.Contains(col.gameObject)) return;

            _targets.Add(col.gameObject);
        }

        private void OnTriggerExit2D(Collider2D col)
        {
            if (!col.TryGetComponent<IDamageable>(out _)) return;

            _targets.Remove(col.gameObject);
        }
    }
}