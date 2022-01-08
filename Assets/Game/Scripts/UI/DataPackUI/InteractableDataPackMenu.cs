using Game.Scripts.Gameplay.Entity;
using UnityEngine;

namespace Game.Scripts.UI.DataPackUI
{
    public class InteractableDataPackMenu : MonoBehaviour, IInteractable
    {
        [SerializeField] private DataPackMenu _dataPackMenu;

        public void Interact()
        {
            _dataPackMenu.OpenMenu();
        }

        public string VisibleName()
        {
            return "DataPacks statue";
        }
    }
}