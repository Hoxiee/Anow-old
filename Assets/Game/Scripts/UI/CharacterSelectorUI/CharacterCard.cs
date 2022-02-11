using DG.Tweening;
using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.UI.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.CharacterSelectorUI
{
    public class CharacterCard : AbstractToggleCard
    {
        [SerializeField] private CharacterComponent character;
        [Header("General")]
        [SerializeField] private Image iconImage;
        
        [Header("Animation")]
        [SerializeField] private float duration = 0.25f;
        
        private readonly Vector2 _normalSize = Vector2.one;
        private readonly Vector2 _selectedSize = Vector2.one * 1.1f;

        private CharacterSelectorMenu _menu;

        protected override void OnUpdateSelected()
        {
            _menu ??= FindObjectOfType<CharacterSelectorMenu>();
            
            _menu.SetCharacter(character);
        }

        protected override void OnSelected()
        {
            transform.DOScale(_selectedSize, duration);
        }

        protected override void OnDeselected()
        {
            transform.DOScale(_normalSize, duration);
        }

        internal void Init(CharacterComponent component)
        {
            character = component;
            if (character.Icon != null) iconImage.sprite = character.Icon;
        }
    }
}