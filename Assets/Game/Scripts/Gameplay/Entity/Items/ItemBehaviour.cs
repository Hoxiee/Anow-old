using UnityEngine;

namespace Game.Scripts.Gameplay.Entity.Items
{
    public class ItemBehaviour : MonoBehaviour, IInteractable
    {
        public void Interact()
        {
            Debug.Log(name);
        }

        public string VisibleName()
        {
            return $"Item: {name}";
        }
    }
}