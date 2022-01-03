using Game.Scripts.UI.Base;
using UnityEngine;
using UnityEngine.UI;
using AnimationInfo = Game.Scripts.Core.Animator.AnimationInfo;

namespace Game.Scripts.UI.CharacterSelectorUI
{
    public class AnimationCard : AbstractToggleCard
    {
        [SerializeField] private new AnimationInfo animation;
        [Space]
        [SerializeField] private Text nameText;

        private CharacterSelectorMenu _menu;

        protected override void OnStart()
        {
            base.OnStart();
            
            _menu = FindObjectOfType<CharacterSelectorMenu>();
        }

        public override void OnUpdateSelected()
        {
            base.OnUpdateSelected();
            
            _menu.SetAnimation(animation.Name);
        }

        internal void Init(AnimationInfo initAnimation)
        {
            animation = initAnimation;
            nameText.text = $"{animation.Name} {animation.Frames.Count}";
        }
    }
}