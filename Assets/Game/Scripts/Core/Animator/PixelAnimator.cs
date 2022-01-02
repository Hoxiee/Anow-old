using System.Collections.Generic;
using Game.Scripts.Core.Settings;
using UnityEngine;

namespace Game.Scripts.Core.Animator
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class PixelAnimator : MonoBehaviour
    {
        private Dictionary<string, AnimationInfo> _animations;
        private SpriteRenderer _spriteRenderer;
        private int _currentFrameIndex;

        internal string CurrentState { get; private set; } = string.Empty;

        private void Start()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        internal void Init(Dictionary<string, AnimationInfo> animationFrames)
        {
            _animations = animationFrames;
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
                InvokeRepeating(nameof(Animate), 0, GameConfig.DefaultAnimationSpeed);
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
            _spriteRenderer.sprite = _animations[CurrentState].Frames[_currentFrameIndex];

            _currentFrameIndex = _currentFrameIndex >= _animations[CurrentState].Frames.Count - 1
                ? 0
                : _currentFrameIndex + 1;
        }
    }
}