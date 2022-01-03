using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using AnimationInfo = Game.Scripts.Core.Animator.AnimationInfo;

namespace Game.Scripts.UI.CharactersUI
{
    [RequireComponent(typeof(Animator), typeof(Toggle))]
    public class CharacterSelectorAnimationCardBehaviour : MonoBehaviour, ISelectHandler
    {
        [SerializeField] private new AnimationInfo animation;
        [Space]
        [SerializeField] private Text nameText;
        
        private static readonly int IsOn = Animator.StringToHash("IsOn");

        private CharacterSelectorMenuBehaviour _menuBehaviour;
        private ToggleGroup _contentToggleGroup;
        private Toggle _toggle;
        private Animator _animator;
        
        private void Start()
        {
            _menuBehaviour = FindObjectOfType<CharacterSelectorMenuBehaviour>();
            _contentToggleGroup = GetComponentInParent<ToggleGroup>();
            _toggle = GetComponent<Toggle>();
            _animator = GetComponent<Animator>();

            _toggle.group = _contentToggleGroup;
        }

        public void OnSelect(BaseEventData eventData)
        {
            _toggle.isOn = true;
        }

        public void OnUpdateSelected()
        {
            _animator.SetBool(IsOn, _toggle.isOn);
            
            if (!_toggle.isOn) return;
            _menuBehaviour.SetAnimation(animation.Name);
        }

        internal void Init(AnimationInfo initAnimation)
        {
            animation = initAnimation;
            nameText.text = initAnimation.Name;
        }
    }
}