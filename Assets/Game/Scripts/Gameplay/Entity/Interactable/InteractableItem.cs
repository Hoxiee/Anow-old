using UnityEngine;
using UnityEngine.Events;

namespace Game.Scripts.Gameplay.Entity.Interactable
{
    public class InteractableItem : MonoBehaviour, IInteractable
    {
        [SerializeField] private string visibleName;
            
        [SerializeField] private UnityEvent OnInteract;

        public void Interact()
        {
            OnInteract?.Invoke();
        }

        public string VisibleName()
        {
            return visibleName;
        }
    }
}