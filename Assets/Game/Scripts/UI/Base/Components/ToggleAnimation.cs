using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Scripts.UI.Base.Components
{
    [RequireComponent(typeof(Toggle))]
    public class ToggleAnimation : MonoBehaviour
    {
        [Header("Animations")]
        [SerializeField] private float duration = 0.25f;
        [Space]
        [SerializeField] private AnimationImage[] animationImage;
        [SerializeField] private AnimationText[] animationText;

        private Toggle _toggle;
        private EventSystem _eventSystem;

        private void Awake()
        {
            _toggle = GetComponent<Toggle>();
            _eventSystem = EventSystem.current;
            
            _toggle.onValueChanged.AddListener(UpdateValue);
        }
        public void UpdateValue(bool isOn)
        {
            if (isOn)
            {
                EnableAnimation();
            }
            else
            {
                DisableAnimation();
            }
        }

        private void EnableAnimation()
        {
            foreach (var anim in animationImage)
            {
                anim.Image.DOColor(anim.EnabledColor, duration);
            }
            
            foreach (var anim in animationText)
            {
                anim.Text.DOColor(anim.EnabledColor, duration);
            }
        }

        private void DisableAnimation()
        {
            foreach (var anim in animationImage)
            {
                anim.Image.DOColor(anim.DisabledColor, duration);
            }
            
            foreach (var anim in animationText)
            {
                anim.Text.DOColor(anim.DisabledColor, duration);
            }
        }

        [System.Serializable]
        private class AnimationImage
        {
            public Image Image;
            [Space]
            public Color DisabledColor;
            public Color EnabledColor;
        }

        [System.Serializable]
        private class AnimationText
        {
            public Text Text;
            [Space]
            public Color DisabledColor;
            public Color EnabledColor;
        }
    }
}