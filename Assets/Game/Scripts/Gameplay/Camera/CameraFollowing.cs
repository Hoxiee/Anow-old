using DG.Tweening;
using UnityEngine;

namespace Game.Scripts.Gameplay.Camera
{
    // TODO: Add null target handler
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

        private void Awake()
        {
            Camera = GetComponent<UnityEngine.Camera>();
        }

        private void Start()
        {
            ChangeZoom(zoom);
        }

        private void LateUpdate()
        {
            if (isFollow)
            {
                Follow();
            }
        }

        internal void ChangeZoom(float value)
        {
            Camera.DOOrthoSize(value, 0.5f);
        }

        internal void ChangeFollow(bool value)
        {
            isFollow = value;
        }

        internal void ChangeTarget(Transform newTarget)
        {
            target = newTarget;
        }

        private void Follow()
        {
            transform.position = Vector3.SmoothDamp(
                transform.position,
                target.position + offset,
                ref _velocity,
                smoothTime);
        }
    }
}
