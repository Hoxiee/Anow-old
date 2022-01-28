using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.Core.Animator
{
    public class PixelAnimator : MonoBehaviour
    {
        [SerializeField] private Sprite defaultSprite;
        
        private Dictionary<string, AnimationInfo> _animations;
        private int _currentFrameIndex;
        private float _framerate;
        private bool _isImage;
        private bool _isRepeated;

        private SpriteRenderer _spriteRenderer;
        private Image _image;

        internal Action AnimationFinished;
        internal Action<string> AnimationStarted, AnimationChanged, AnimationStopped;
        internal Action<int> FrameChanged;
        internal string CurrentState { get; private set; } = string.Empty;

        private void OnEnable()
        {
            ContinueAnimation();
        }

        private void OnDisable()
        {
            StopAnimation();
        }

        internal void Init(Dictionary<string, AnimationInfo> animationFrames, float framerate)
        {
            _animations = animationFrames;
            _framerate = framerate;

            _isImage = TryGetComponent(out Image _);
            if (_isImage)
                _image = GetComponent<Image>();
            else
                _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        internal int GetAnimationLength()
        {
            return _animations[CurrentState].Frames.Count;
        }

        internal float GetAnimationDuration()
        {
            return _animations[CurrentState].Frames.Count / _framerate;
        }

        internal string GetCurrentAnimation()
        {
            return CurrentState;
        }

        internal int GetCurrentFrame()
        {
            return _currentFrameIndex;
        }

        internal float GetFramerate()
        {
            return _framerate;
        }

        internal void ContinueAnimation()
        {
            if (!string.IsNullOrEmpty(CurrentState))
                InvokeRepeating(nameof(Animate), 0, 1.0f / _framerate);
        }

        internal bool StartAnimation(string state, bool repeated = true)
        {
            _currentFrameIndex = 0;
            _isRepeated = repeated;
            
            StopAnimation();
            if (SetState(state) == false) return false;
            ContinueAnimation();
            
            AnimationStarted?.Invoke(CurrentState);

            return true;
        }

        internal void StopAnimation()
        {
            CancelInvoke();
            
            AnimationStopped?.Invoke(CurrentState);
        }

        private bool SetState(string state)
        {
            CurrentState = string.Empty;
            _currentFrameIndex = 0;

            if (_animations.ContainsKey(state) == false || _animations[state].Frames.Count < 1)
            {
                if (_isImage == false && defaultSprite != null)
                    _spriteRenderer.sprite = defaultSprite;
                
                AnimationChanged?.Invoke(CurrentState);
                return false;
            }

            CurrentState = state;
            
            AnimationChanged?.Invoke(CurrentState);

            return true;
        }

        private void Animate()
        {
            if (_animations.Count == 0) return;

            if (_isImage)
                _image.sprite = _animations[CurrentState].Frames[_currentFrameIndex];
            else
            {
                _spriteRenderer.sprite = _animations[CurrentState].Frames[_currentFrameIndex];
                
                _spriteRenderer.transform.localPosition = _animations[CurrentState].Offset[_currentFrameIndex];
            }

            FrameChanged?.Invoke(_currentFrameIndex);
            
            _currentFrameIndex = _currentFrameIndex >= _animations[CurrentState].Frames.Count - 1
                ? 0
                : _currentFrameIndex + 1;

            if (_currentFrameIndex == 0)
            {
                if (_isRepeated == false)
                    StopAnimation();
                    
                AnimationFinished?.Invoke();
            }
        }
    }
}