using UnityEngine;

namespace Game.Scripts.Gameplay.Entity.Items
{
    public class ItemBehaviour : MonoBehaviour, IInteractable
    {
        public GameObject Interact()
        {
            Debug.LogWarning(name);
            
            return gameObject;
        }
    }
}