using Game.Scripts.UI.Base;
using UnityEngine;
using UnityEngine.Events;

namespace Game.Scripts.Gameplay.Entity.Interactable
{
    public class InteractableItem : MonoBehaviour, IInteractable
    {
        [SerializeField] private string visibleName;
            
        [SerializeField] private UnityEvent OnInteract;

        private MenuManager _menuManager;
        
        public void Interact()
        {
            OnInteract?.Invoke();
        }

        public string VisibleName()
        {
            return visibleName;
        }

        public void ShowMenu(Menu menu)
        {
            _menuManager ??= FindObjectOfType<MenuManager>();
            
            _menuManager.Show(menu, false);
        }
    }
}