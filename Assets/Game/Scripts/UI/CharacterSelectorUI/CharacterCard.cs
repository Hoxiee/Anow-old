using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.UI.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.CharacterSelectorUI
{
    public class CharacterCard : AbstractToggleCard
    {
        [SerializeField] private CharacterComponent character;
        [Space]
        [SerializeField] private Image iconImage;

        private CharacterSelectorMenu _menu;

        protected override void OnStart()
        {
            base.OnStart();
            
            _menu = FindObjectOfType<CharacterSelectorMenu>();
        }
        
        public override void OnUpdateSelected()
        {
            base.OnUpdateSelected();
            
            _menu.SetCharacter(character);
        }

        internal void Init(CharacterComponent component)
        {
            character = component;
            if (character.Icon != null) iconImage.sprite = character.Icon;
        }
    }
}