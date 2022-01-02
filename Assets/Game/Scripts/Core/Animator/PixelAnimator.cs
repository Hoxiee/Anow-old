using System.Collections.Generic;
using Game.Scripts.Core.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.Core.Animator
{
    public class PixelAnimator : MonoBehaviour
    {
        private Dictionary<string, AnimationInfo> _animations;
        private int _currentFrameIndex;
        private float _framerate;
        private bool _useImage;

        private SpriteRenderer _spriteRenderer;
        private Image _image;

        internal string CurrentState { get; private set; } = string.Empty;

        internal void Init(Dictionary<string, AnimationInfo> animationFrames, float framerate)
        {
            _animations = animationFrames;
            _framerate = framerate;

            _useImage = TryGetComponent(out Image _);
            if (_useImage)
                _image = GetComponent<Image>();
            else
                _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        internal void StartAnimation(string state)
        {
            StopAnimation();
            SetState(state);
            _currentFrameIndex = 0;
            ContinueAnimation();
        }

        internal void StopAnimation()
        {
            CancelInvoke();
        }

        internal void ContinueAnimation()
        {
            if (!string.IsNullOrEmpty(CurrentState))
                InvokeRepeating(nameof(Animate), 0, 1.0f / _framerate);
        }

        private void SetState(string state)
        {
            CurrentState = string.Empty;
            _currentFrameIndex = 0;

            if (_animations is null) return;
            if (!_animations.ContainsKey(state)) return;

            CurrentState = state;
        }

        private void Animate()
        {
            if (_useImage)
                _image.sprite = _animations[CurrentState].Frames[_currentFrameIndex];
            else
                _spriteRenderer.sprite = _animations[CurrentState].Frames[_currentFrameIndex];

            _currentFrameIndex = _currentFrameIndex >= _animations[CurrentState].Frames.Count - 1
                ? 0
                : _currentFrameIndex + 1;
        }
    }
}