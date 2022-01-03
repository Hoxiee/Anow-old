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

        private PixelAnimator _pixelAnimator;

        private CharacterComponent _character;
        private string _currentState = "idle";

        private void Start()
        {
            _pixelAnimator = GetComponentInChildren<PixelAnimator>();
        }

        public void StartVisualization(CharacterComponent character)
        {
            if (_character == character) return;

            _character = character;
            
            _pixelAnimator.Init(_character.Animations, _character.Framerate);
            
            StartVisualization();
        }

        public void StartVisualization()
        {
            if (_character?.Animations == null || !_character.Animations.ContainsKey(_currentState))
            {
                characterVisualizeImage.sprite = defaultSprite;
                return;
            }

            _pixelAnimator.StartAnimation(_currentState);
        }

        public void StopVisualization()
        {
            _pixelAnimator.StopAnimation();
        }

        public void ChangeAnimation(string state)
        {
            _currentState = state;
            StartVisualization();
        }
    }
}