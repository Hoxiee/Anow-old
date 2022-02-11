using DG.Tweening;
using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.UI.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.CharacterSelectorUI
{
    public class CharacterCard : AbstractToggleCard
    {
        [Header("General")]
        [SerializeField] private CharacterComponent character;
        [Space]
        [SerializeField] private Image iconImage;
        
        [Header("Animation")]
        [SerializeField] private float duration = 0.25f;
        [SerializeField] private Vector2 normalSize = Vector2.one;
        [SerializeField] private Vector2 selectedSize = Vector2.one;

        private CharacterSelectorMenu _menu;

        protected override void OnUpdateSelected()
        {
            _menu ??= FindObjectOfType<CharacterSelectorMenu>();
            
            _menu.SetCharacter(character);
        }

        protected override void OnSelected()
        {
            transform.DOScale(selectedSize, duration);
        }

        protected override void OnDeselected()
        {
            transform.DOScale(normalSize, duration);
        }

        internal void Init(CharacterComponent component)
        {
            character = component;
            if (character.Icon != null) iconImage.sprite = character.Icon;
        }
    }
}