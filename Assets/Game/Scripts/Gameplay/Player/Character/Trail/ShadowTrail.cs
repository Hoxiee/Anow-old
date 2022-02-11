using UnityEngine;

namespace Game.Scripts.Gameplay.Player.Character.Trail
{
    public class ShadowTrail : MonoBehaviour
    {
        public bool emitting;
        [Space]
        public GameObject shadowPrefab;
        public SpriteRenderer spriteRenderer;
        [Space]
        public float distanceBetweenShadows = 0.2f;
        public float destroyTime = 0.1f;
        
        private Vector2 _latestPosition = Vector2.zero;

        private void LateUpdate()
        {
            if (emitting == false) return;

            if (Vector2.Distance(_latestPosition, transform.localPosition) < distanceBetweenShadows) return;
            
            _latestPosition = transform.localPosition;

            SpawnShadow();
        }

        private void SpawnShadow()
        {
            var shadow = Instantiate(shadowPrefab, transform.position, transform.rotation);

            Destroy(shadow, destroyTime);

            var shadowRenderer = shadow.GetComponent<SpriteRenderer>();
            shadow.transform.localScale = transform.localScale;
            shadow.transform.localPosition = transform.localPosition +
                                             spriteRenderer.transform.localPosition * shadow.transform.localScale.x;
            shadowRenderer.sprite = spriteRenderer.sprite;
            shadowRenderer.size = spriteRenderer.size;
            shadowRenderer.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
        }
    }
}