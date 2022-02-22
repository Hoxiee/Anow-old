using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.Base.Components
{
    [RequireComponent(typeof(TabButton))]
    public class TabAnimation : MonoBehaviour
    {
        [Header("Animations")]
        [SerializeField] private List<ImageAnimation> image;
        [SerializeField] private List<TextAnimation> text;

        private void Awake()
        {
            foreach (var anim in image)
            {
                anim.UpdateNormalColor();
            }
            
            foreach (var anim in text)
            {
                anim.UpdateNormalColor();
            }
        }

        private void OnDestroy()
        {
            foreach (var anim in image)
            {
                anim.StopAnimation();
            }
            
            foreach (var anim in text)
            {
                anim.StopAnimation();
            }
        }

        public void Run_ActivationAnimation()
        {
            foreach (var anim in image)
            {
                anim.RunActivationAnimation();
            }
            
            foreach (var anim in text)
            {
                anim.RunActivationAnimation();
            }
        }

        public void Run_DeactivationAnimation()
        {
            foreach (var anim in image)
            {
                anim.RunDeactivationAnimation();
            }
            
            foreach (var anim in text)
            {
                anim.RunDeactivationAnimation();
            }
        }

        [System.Serializable]
        public class ImageAnimation
        {
            [SerializeField] private Image image;
            [Space]
            [SerializeField] private float duration;
            [SerializeField] private Color activeColor;

            private Color _normalColor;

            public void UpdateNormalColor()
            {
                _normalColor = image.color;
            }

            public void RunActivationAnimation()
            {
                image.DOColor(activeColor, duration);
            }

            public void RunDeactivationAnimation()
            {
                image.DOColor(_normalColor, duration);
            }

            public void StopAnimation()
            {
                image.DOKill();
            }
        }

        [System.Serializable]
        public class TextAnimation
        {
            [SerializeField] private Text text;
            [Space]
            [SerializeField] private float duration;
            [SerializeField] private Color activeColor;

            private Color _normalColor;

            public void UpdateNormalColor()
            {
                _normalColor = text.color;
            }

            public void RunActivationAnimation()
            {
                text.DOColor(activeColor, duration);
            }

            public void RunDeactivationAnimation()
            {
                text.DOColor(_normalColor, duration);
            }

            public void StopAnimation()
            {
                text.DOKill();
            }
        }
    }
}