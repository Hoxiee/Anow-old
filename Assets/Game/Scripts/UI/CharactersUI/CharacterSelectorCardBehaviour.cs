using Game.Scripts.Core.DataPack.Components;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Scripts.UI.CharactersUI
{
    [RequireComponent(typeof(Animator), typeof(Toggle))]
    public class CharacterSelectorCardBehaviour : MonoBehaviour, ISelectHandler
    {
        [SerializeField] private CharacterComponent character;
        [Space]
        [SerializeField] private Image iconImage;
        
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
            _menuBehaviour.SetCharacter(character);
        }

        internal void Init(CharacterComponent component)
        {
            character = component;
            if (character.Icon != null) iconImage.sprite = character.Icon;
        }
    }
}