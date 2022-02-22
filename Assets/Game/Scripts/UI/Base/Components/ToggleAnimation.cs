using System;
using DG.Tweening;
using UnityEngine;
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
        [SerializeField] private AnimationTransform[] animationTransform;

        private Toggle _toggle;

        private void Awake()
        {
            _toggle = GetComponent<Toggle>();
            
            _toggle.onValueChanged.AddListener(UpdateValue);
        }

        private void Start()
        {
            foreach (var anim in animationImage)
            {
                anim.DisabledColor = anim.Image.color;
            }
            
            foreach (var anim in animationText)
            {
                anim.DisabledColor = anim.Text.color;
            }
        }

        private void OnDisable()
        {
            DisableAnimation();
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
            
            foreach (var anim in animationTransform)
            {
                anim.RectTransform.DOAnchorPos(anim.EnabledAnchorPos, duration);
                anim.RectTransform.DOSizeDelta(anim.EnabledSize, duration);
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
            
            foreach (var anim in animationTransform)
            {
                anim.RectTransform.DOAnchorPos(anim.DisabledAnchorPos, duration);
                anim.RectTransform.DOSizeDelta(anim.DisabledSize, duration);
            }
        }

        [System.Serializable]
        private class AnimationImage
        {
            public Image Image;
            [Space]
            [HideInInspector] public Color DisabledColor;
            public Color EnabledColor;
        }

        [System.Serializable]
        private class AnimationText
        {
            public Text Text;
            [Space]
            [HideInInspector] public Color DisabledColor;
            public Color EnabledColor;
        }

        [System.Serializable]
        private class AnimationTransform
        {
            public RectTransform RectTransform;
            
            [Header("Disabled")]
            public Vector2 DisabledAnchorPos;
            public Vector2 DisabledSize;
            
            [Header("Enabled")]
            public Vector2 EnabledAnchorPos;
            public Vector2 EnabledSize;
        }
    }
}