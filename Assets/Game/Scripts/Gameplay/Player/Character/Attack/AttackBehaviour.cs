using System;
using System.Collections.Generic;
using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.Gameplay.Entity;
using UnityEngine;

namespace Game.Scripts.Gameplay.Player.Character.Attack
{
    public class AttackBehaviour : MonoBehaviour
    {
        [SerializeField] private AttackTrigger attackTriggerPrefab;
        
        private readonly List<GameObject> _targets = new List<GameObject>();

        internal IEnumerable<GameObject> Targets => _targets;
        
        internal void Attack(int damage)
        {
            foreach (var target in _targets)
            {
                target.GetComponent<IDamageable>().ApplyDamage(damage);
            }
            
            RemoveTriggers();
        }

        internal void AddTarget(GameObject target)
        {
            if (_targets.Contains(target) == false)
            {
                _targets.Add(target);
            }
        }

        internal void RemoveTarget(GameObject target)
        {
            _targets.Remove(target);
        }

        internal void UpdateTriggers(IEnumerable<CharacterComponent.AttackTrigger> triggers)
        {
            RemoveTriggers();

            foreach (var trigger in triggers)
            {
                var triggerObject = Instantiate(attackTriggerPrefab, transform).gameObject;

                switch (trigger.Shape)
                {
                    case CharacterComponent.AttackTriggerShape.Cube:
                        var boxCollider = triggerObject.AddComponent<BoxCollider2D>();
                        boxCollider.isTrigger = true;
                        boxCollider.size = trigger.Size;
                        boxCollider.transform.localPosition = trigger.Offset;
                        boxCollider.transform.localEulerAngles = new Vector3(0, 0, trigger.Rotation);
                        break;
                    case CharacterComponent.AttackTriggerShape.Capsule:
                        var capsuleCollider = triggerObject.AddComponent<CapsuleCollider2D>();
                        capsuleCollider.isTrigger = true;
                        capsuleCollider.size = trigger.Size;
                        capsuleCollider.transform.localPosition = trigger.Offset;
                        capsuleCollider.transform.localEulerAngles = new Vector3(0, 0, trigger.Rotation);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }

        internal void RemoveTriggers()
        {
            var attackTriggers = GetComponentsInChildren<AttackTrigger>();

            foreach (var trigger in attackTriggers)
            {
                Destroy(trigger.gameObject);
            }
        }
    }
}