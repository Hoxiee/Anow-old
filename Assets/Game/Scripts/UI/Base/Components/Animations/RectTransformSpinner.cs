using UnityEngine;

namespace Game.Scripts.UI.Base.Components.Animations
{
    [RequireComponent(typeof(RectTransform))]
    public class RectTransformSpinner : MonoBehaviour
    {
        [SerializeField] private float rotatePerSecond;
        
        private void Update()
        {
            var degreesPerSecond = -360 / rotatePerSecond;
            transform.Rotate(new Vector3(0, 0, Time.unscaledDeltaTime * degreesPerSecond));
        }
    }
}