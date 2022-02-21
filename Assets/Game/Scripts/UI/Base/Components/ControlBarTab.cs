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
        
        protected override void OnSelected()
        {
            SelectAnimation();
            
            controlBarWithTabs.SwitchSection(sectionName);
        }

        protected override void OnDeselected()
        {
            DeselectAnimation();
        }

        private void SelectAnimation()
        {
            foreach (var anim in animationImage)
            {
                anim.Image.DOColor(anim.SelectedColor, duration);
            }
            
            foreach (var anim in animationText)
            {
                anim.Text.DOColor(anim.SelectedColor, duration);
            }
        }

        private void DeselectAnimation()
        {
            foreach (var anim in animationImage)
            {
                anim.Image.DOColor(anim.NormalColor, duration);
            }
            
            foreach (var anim in animationText)
            {
                anim.Text.DOColor(anim.NormalColor, duration);
            }
        }

        [System.Serializable]
        private class AnimationImage
        {
            public Image Image;
            [Space]
            public Color NormalColor = new Color32(0xFE, 0xE0, 0xBC, 255);
            public Color SelectedColor = new Color32(0x20, 0x20, 0x22, 192);
        }

        [System.Serializable]
        private class AnimationText
        {
            public Text Text;
            [Space]
            public Color NormalColor = new Color32(0x20, 0x20, 0x22, 192);
            public Color SelectedColor = new Color32(0xFE, 0xE0, 0xBC, 255);
        }
    }
}