using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.Base
{
    [System.Serializable]
    public class AnimationClip
    {
        [SerializeField] private string clipName;
        [Space]
        [SerializeField] private List<ImageAnimation> image;
        [SerializeField] private List<TextAnimation> text;
        [SerializeField] private List<RectTransformAnimation> rectTransform;

        public string Name => clipName;

        public void UpdateDefaultValues()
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

        public void RunAnimation(bool skipAnimation = false, bool rollback = false)
        {
            foreach (var anim in image)
            {
                anim.RunAnimation(skipAnimation, rollback);
            }

            foreach (var anim in text)
            {
                anim.RunAnimation(skipAnimation, rollback);
            }

            foreach (var anim in rectTransform)
            {
                anim.RunAnimation(skipAnimation, rollback);
            }
        }

        public abstract class AbstractAnimation
        {
            public abstract void UpdateDefaultValues();
            public abstract void RunAnimation(bool skip = false, bool rollback = false);
        }

        [System.Serializable]
        public class ImageAnimation : AbstractAnimation
        {
            [SerializeField] private Image image;
            [Space] [SerializeField] private float delay;
            [SerializeField] private float duration;
            [SerializeField] private Color targetColor;

            private Color _defaultColor;

            public override void UpdateDefaultValues()
            {
                _defaultColor = image.color;
            }

            public override void RunAnimation(bool skip = false, bool rollback = false)
            {
                if (skip)
                {
                    image.color = rollback ? _defaultColor : targetColor;
                }
                else
                {
                    image.DOColor(rollback ? _defaultColor : targetColor, duration).SetDelay(delay);
                }
            }
        }

        [System.Serializable]
        public class TextAnimation : AbstractAnimation
        {
            [SerializeField] private Text text;
            [Space] [SerializeField] private float delay;
            [SerializeField] private float duration;
            [SerializeField] private Color targetColor;

            private Color _defaultColor;

            public override void UpdateDefaultValues()
            {
                _defaultColor = text.color;
            }

            public override void RunAnimation(bool skip = false, bool rollback = false)
            {
                if (skip)
                {
                    text.color = rollback ? _defaultColor : targetColor;
                }
                else
                {
                    text.DOColor(rollback ? _defaultColor : targetColor, duration).SetDelay(delay);
                }
            }
        }

        [System.Serializable]
        public class RectTransformAnimation : AbstractAnimation
        {
            [SerializeField] private RectTransform rect;
            [Space] [SerializeField] private AnchoredAnimation anchored;
            [SerializeField] private SizeAnimation size;

            public override void UpdateDefaultValues()
            {
                anchored.SetDefault(rect.anchoredPosition);
                size.SetDefault(rect.sizeDelta);
            }

            public override void RunAnimation(bool skip = false, bool rollback = false)
            {
                if (anchored.enabled)
                {
                    if (skip)
                    {
                        rect.anchoredPosition = rollback ? anchored.defaultPos : anchored.targetPos;
                    }
                    else
                    {
                        var tween = rect
                            .DOAnchorPos(rollback ? anchored.defaultPos : anchored.targetPos, anchored.duration)
                            .SetDelay(anchored.delay);

                        if (anchored.curve.length > 0)
                        {
                            tween.SetEase(anchored.curve);
                        }
                    }
                }

                if (size.enabled)
                {
                    if (skip)
                    {
                        rect.sizeDelta = rollback ? size.defaultSize : size.targetSize;
                    }
                    else
                    {
                        var tween = rect
                            .DOSizeDelta(rollback ? size.defaultSize : size.targetSize, size.duration)
                            .SetDelay(size.delay);

                        if (size.curve.length > 0)
                        {
                            tween.SetEase(size.curve);
                        }
                    }
                }
            }

            [System.Serializable]
            private struct AnchoredAnimation
            {
                public bool enabled;
                public AnimationCurve curve;
                public float delay;
                public float duration;
                public Vector2 targetPos;

                [HideInInspector] public Vector2 defaultPos;

                public void SetDefault(Vector2 pos)
                {
                    defaultPos = pos;
                }
            }

            [System.Serializable]
            private struct SizeAnimation
            {
                public bool enabled;
                public AnimationCurve curve;
                public float delay;
                public float duration;
                public Vector2 targetSize;

                [HideInInspector] public Vector2 defaultSize;

                public void SetDefault(Vector2 size)
                {
                    defaultSize = size;
                }
            }
        }
    }
}