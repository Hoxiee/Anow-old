using Game.Scripts.Gameplay.Entity;
using UnityEngine;

namespace Game.Scripts.UI.CharacterSelectorUI
{
    public class InteractableCharacterSelectorMenu : MonoBehaviour, IInteractable
    {
        [SerializeField] private CharacterSelectorMenu _characterSelectorMenu;
        
        public void Interact()
        {
            _characterSelectorMenu.OpenMenu();
        }

        public string VisibleName()
        {
            return "Character selection altar";
        }
    }
}