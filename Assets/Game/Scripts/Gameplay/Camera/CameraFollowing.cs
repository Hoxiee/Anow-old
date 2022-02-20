using DG.Tweening;
using UnityEngine;

namespace Game.Scripts.Gameplay.Camera
{
    // TODO: Add null target handler
    // TODO: Add zoom system
    public class CameraFollowing : MonoBehaviour
    {
        [SerializeField] private bool isFollow = true;
        
        [Header("General")]
        [SerializeField] private Transform target;
        
        [Header("Config")]
        [SerializeField] private float smoothTime = 0.5f;
        [SerializeField] private Vector3 offset;
        [SerializeField] private float zoom;

        private Vector3 _velocity;
        
        public UnityEngine.Camera Camera { get; private set; }

        public Transform Target => target;
        public bool IsFollow => isFollow;
        public float Zoom => zoom;

        private void Start()
        {
            Camera = GetComponent<UnityEngine.Camera>();
            
            ChangeZoom(zoom);
        }

        private void LateUpdate()
        {
            if (isFollow) Follow();
        }

        private void Follow()
        {
            transform.position = Vector3.SmoothDamp(
                transform.position,
                target.position + offset,
                ref _velocity,
                smoothTime);
        }

        internal void ChangeZoom(float newValue)
        {
            Camera.DOOrthoSize(newValue, 0.5f);
        }

        internal void ChangeTarget(Transform newTarget)
        {
            target = newTarget;
        }
    }
}
