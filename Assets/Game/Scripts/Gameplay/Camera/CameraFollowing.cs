using DG.Tweening;
using UnityEngine;

namespace Game.Scripts.Gameplay.Camera
{
    // TODO: Add null target handler
    // TODO: Add zoom system
    public class CameraFollowing : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [Space]
        [SerializeField] private float smoothTime = 0.5f;
        [SerializeField] private Vector3 offset;
        [SerializeField] private float zoom;

        private UnityEngine.Camera _camera;
        private Vector3 _velocity;

        private void Start()
        {
            _camera = GetComponent<UnityEngine.Camera>();
            
            ChangeZoom(zoom);
        }

        private void LateUpdate()
        {
            Follow();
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
            _camera.DOOrthoSize(newValue, 0.5f);
        }

        internal void ChangeTarget(Transform newTarget)
        {
            target = newTarget;
        }
    }
}
