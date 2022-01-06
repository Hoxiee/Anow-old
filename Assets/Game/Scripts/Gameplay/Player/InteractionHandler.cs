using System;
using System.Collections.Generic;
using Game.Scripts.Gameplay.Entity;
using UnityEngine;

namespace Game.Scripts.Gameplay.Player
{
    [RequireComponent(typeof(CircleCollider2D))]
    public class InteractionHandler : MonoBehaviour
    {
        [SerializeField] private List<GameObject> _nearestObjects;

        private void OnTriggerEnter2D(Collider2D col)
        {
            if (!col.TryGetComponent(typeof(IInteractable), out _)) return;
            
            if (_nearestObjects.Contains(col.gameObject)) return;
                
            _nearestObjects.Add(col.gameObject);

            col.GetComponent<IInteractable>().Interact();
        }

        private void OnTriggerExit2D(Collider2D col)
        {
            if (!col.TryGetComponent(typeof(IInteractable), out _)) return;
            
            _nearestObjects.Remove(col.gameObject);
        }

        private void FixedUpdate()
        {
            if (_nearestObjects.Count == 0) return;
            
            
        }

        private GameObject GetNearestObject()
        {
            GameObject nearest = null;
            var minDistance = float.MaxValue;
            foreach (var nearestObject in _nearestObjects)
            {
                var distance = Vector3.Distance(nearestObject.transform.position, transform.position);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearest = nearestObject;
                }
            }

            return nearest;
        }
    }
}