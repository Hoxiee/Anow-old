using Game.Scripts.Core.Animator;
using Game.Scripts.Core.DataPack.Components;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.CharacterSelectorUI
{
    public class CharacterVisualization : MonoBehaviour
    {
        [SerializeField] private Image characterVisualizationImage;
        [SerializeField] private Sprite defaultSprite;

        private PixelAnimator _pixelAnimator;

        private CharacterComponent _character;
        private string _currentState = "idle";

        private void Start()
        {
            _pixelAnimator = GetComponentInChildren<PixelAnimator>();
        }

        public void Init(CharacterComponent character)
        {
            if (_character == character) return;

            _character = character;
            
            _pixelAnimator.Init(_character.Animations, _character.Framerate);
            
            StartVisualization();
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

        private void StartVisualization()
        {
            if (_character?.Animations == null || !_character.Animations.ContainsKey(_currentState))
            {
                characterVisualizationImage.sprite = defaultSprite;
                return;
            }

            _pixelAnimator.StartAnimation(_currentState);
        }
    }
}