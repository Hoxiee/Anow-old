using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.Base.Components
{
    [AddComponentMenu("Anow/UI/UI Animation", 38)]
    public class UIAnimation : MonoBehaviour
    {
        [Header("General")]
        [SerializeField] private bool skipAnimation;
        
        [Header("Animations")]
        [SerializeField] private List<ImageAnimation> image;
        [SerializeField] private List<TextAnimation> text;
        [SerializeField] private List<RectTransformAnimation> rectTransform;

        private void Awake()
        {
            foreach (var anim in image)
            {
                anim.UpdateDefaultValues();
            }
            
            foreach (var anim in text)
            {
                anim.UpdateDefaultValues();
            }
            
            foreach (var anim in rectTransform)
            {
                anim.UpdateDefaultValues();
            }
        }

        private void OnDestroy()
        {
            skipAnimation = true;
            
            StopAllAnimations();
        }

        public void Run_ActivationAnimation()
        {
            foreach (var anim in image)
            {
                anim.RunActivationAnimation(skipAnimation);
            }
            
            foreach (var anim in text)
            {
                anim.RunActivationAnimation(skipAnimation);
            }
            
            foreach (var anim in rectTransform)
            {
                anim.RunActivationAnimation(skipAnimation);
            }
        }

        public void Run_DeactivationAnimation()
        {
            foreach (var anim in image)
            {
                anim.RunDeactivationAnimation(skipAnimation);
            }
            
            foreach (var anim in text)
            {
                anim.RunDeactivationAnimation(skipAnimation);
            }
            
            foreach (var anim in rectTransform)
            {
                anim.RunDeactivationAnimation(skipAnimation);
            }
        }

        private void StopAllAnimations()
        {
            foreach (var anim in image)
            {
                anim.StopAnimation();
            }
            
            foreach (var anim in text)
            {
                anim.StopAnimation();
            }
            
            foreach (var anim in rectTransform)
            {
                anim.StopAnimation();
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

            public void UpdateDefaultValues()
            {
                _normalColor = image.color;
            }

            public void RunActivationAnimation(bool skip)
            {
                if (skip)
                {
                    image.color = activeColor;
                }
                else
                {
                    image.DOColor(activeColor, duration);
                }
            }

            public void RunDeactivationAnimation(bool skip)
            {
                if (skip)
                {
                    image.color = _normalColor;
                }
                else
                {
                    image.DOColor(_normalColor, duration);
                }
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

            public void UpdateDefaultValues()
            {
                _normalColor = text.color;
            }

            public void RunActivationAnimation(bool skip)
            {
                if (skip)
                {
                    text.color = activeColor;
                }
                else
                {
                    text.DOColor(activeColor, duration);
                }
            }

            public void RunDeactivationAnimation(bool skip)
            {
                if (skip)
                {
                    text.color = _normalColor;
                }
                else
                {
                    text.DOColor(_normalColor, duration);
                }
            }

            public void StopAnimation()
            {
                text.DOKill();
            }
        }

        [System.Serializable]
        public class RectTransformAnimation
        {
            [SerializeField] private RectTransform rect;
            [Space]
            [SerializeField] private AnchoredAnimation anchored;
            [SerializeField] private SizeAnimation size;

            public void UpdateDefaultValues()
            {
                anchored.SetNormal(rect.anchoredPosition);
                size.SetNormal(rect.sizeDelta);
            }
            
            public void RunActivationAnimation(bool skip)
            {
                if (anchored.enabled)
                {
                    if (skip)
                    {
                        rect.anchoredPosition = anchored.activePos;
                    }
                    else
                    {
                        rect.DOAnchorPos(anchored.activePos, anchored.duration);
                    }
                }

                if (size.enabled)
                {
                    if (skip)
                    {
                        rect.sizeDelta = size.activeSize;
                    }
                    else
                    {
                        rect.DOSizeDelta(size.activeSize, size.duration);
                    }
                }
            }

            public void RunDeactivationAnimation(bool skip)
            {
                if (anchored.enabled)
                {
                    if (skip)
                    {
                        rect.anchoredPosition = anchored.normalPos;
                    }
                    else
                    {
                        rect.DOAnchorPos(anchored.normalPos, anchored.duration);
                    }
                }

                if (size.enabled)
                {
                    if (skip)
                    {
                        rect.sizeDelta = size.normalSize;
                    }
                    else
                    {
                        rect.DOSizeDelta(size.normalSize, size.duration);
                    }
                }
            }

            public void StopAnimation()
            {
                rect.DOKill();
            }
            
            [System.Serializable]
            private struct AnchoredAnimation
            {
                public bool enabled;
                public float duration;
                public Vector2 activePos;

                [HideInInspector] public Vector2 normalPos;

                public void SetNormal(Vector2 pos)
                {
                    normalPos = pos;
                }
            }
            
            [System.Serializable]
            private struct SizeAnimation
            {
                public bool enabled;
                public float duration;
                public Vector2 activeSize;
                
                [HideInInspector] public Vector2 normalSize;
                
                public void SetNormal(Vector2 size)
                {
                    normalSize = size;
                }
            }
        }
    }
}