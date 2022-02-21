using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.Base.Components
{
    public class ControlBarTab : AbstractToggle
    {
        [Header("Main")]
        [SerializeField] private ControlBarWithTabs controlBarWithTabs;
        [SerializeField] private string sectionName;

        [Header("Animations")]
        [SerializeField] private float duration = 0.25f;
        [Space]
        [SerializeField] private AnimationImage[] animationImage;
        [SerializeField] private AnimationText[] animationText;

        protected override void OnEnabled()
        {
            EnableAnimation();
            
            controlBarWithTabs.SwitchSection(sectionName);
        }

        protected override void OnDisabled()
        {
            DisableAnimation();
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