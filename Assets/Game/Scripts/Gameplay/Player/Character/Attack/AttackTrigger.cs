using System.Linq;
using Game.Scripts.Gameplay.Entity;
using UnityEngine;

namespace Game.Scripts.Gameplay.Player.Character.Attack
{
    public class AttackTrigger : MonoBehaviour
    {
        private AttackBehaviour _attackBehaviour;
        
        private void Awake()
        {
            _attackBehaviour = GetComponentInParent<AttackBehaviour>();
        }

        private void OnTriggerEnter2D(Collider2D col)
        {
            if (!col.TryGetComponent<IDamageable>(out _)) return;

            if (_attackBehaviour.Targets.Contains(col.gameObject)) return;

            _attackBehaviour.AddTarget(col.gameObject);
        }

        private void OnTriggerExit2D(Collider2D col)
        {
            if (!col.TryGetComponent<IDamageable>(out _)) return;

            _attackBehaviour.RemoveTarget(col.gameObject);
        }
    }
}