using UnityEngine;

namespace Game.Scripts.Gameplay.Entity.Test
{
    [RequireComponent(typeof(Interactable), typeof(SpriteRenderer))]
    public class TestDoorEntity : MonoBehaviour
    {
        [SerializeField] private BoxCollider2D boxCollider2D;
        [SerializeField] private SpriteRenderer spriteRenderer;

        public void ToggleDoor()
        {
            boxCollider2D.isTrigger = !boxCollider2D.isTrigger;

            spriteRenderer.color = boxCollider2D.isTrigger 
                ? new Color(0, 0, 0.5f, 0.25f)
                : new Color(0, 0, 0.5f, 1f);
        }
    }
}