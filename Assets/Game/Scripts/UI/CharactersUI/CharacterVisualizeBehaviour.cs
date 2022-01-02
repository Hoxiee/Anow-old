using System;
using Game.Scripts.Core.Animator;
using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.Core.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.CharactersUI
{
    public class CharacterVisualizeBehaviour : MonoBehaviour
    {
        [SerializeField] private Image characterVisualizeImage;
        [SerializeField] private Sprite defaultSprite;

        private CharacterComponent _character;
        private string _currentAnimation = "idle";
        private int _cachedSpriteIndex;

        private void Visualize()
        {
            characterVisualizeImage.sprite = _character.Animations[_currentAnimation].Frames[_cachedSpriteIndex];
            
            _cachedSpriteIndex = _cachedSpriteIndex >= _character.Animations[_currentAnimation].Frames.Count - 1
                ? 0
                : _cachedSpriteIndex + 1;
        }

        public void StartVisualize(CharacterComponent character)
        {
            if (_character == character) return; // TODO: Temporary measure. Fix problem ib CharacterSelectorCardBehaviour

            StopVisualize();
            
            _cachedSpriteIndex = default;

            _character = character;

            if (_character?.Animations == null || !_character.Animations.ContainsKey("idle"))
            {
                characterVisualizeImage.sprite = defaultSprite;
                return;
            }
            
            InvokeRepeating(nameof(Visualize), 0, GameConfig.DefaultAnimationSpeed);
        }

        public void StopVisualize()
        {
            CancelInvoke();
        }
    }
}