using System;
using System.Collections.Generic;
using Game.Scripts.Core.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.Core.Animator
{
    public class PixelAnimator : MonoBehaviour
    {
        [SerializeField] private Sprite defaultSprite;
        
        private Dictionary<string, AnimationInfo> _animations;
        private bool _isImage;

        private SpriteRenderer _spriteRenderer;
        private Image _image;

        internal Action<string> AnimationStarted, AnimationChanged, AnimationStopped;
        internal Action<int> FrameChanged;
        internal Action AnimationFinished;

        internal string CurrentState { get; private set; } = string.Empty;
        internal float AnimationSpeed { get; private set; } = 1f;
        internal float Framerate { get; private set; } = GameConfig.DefaultFramerate;
        internal bool IsRepeated { get; private set; }
        internal int CurrentFrame { get; private set; }

        internal float AnimationDuration => _animations[CurrentState].Frames.Count / Framerate;
        internal float AnimationLength => _animations[CurrentState].Frames.Count;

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
            Framerate = framerate;

            _isImage = TryGetComponent(out Image _);
            if (_isImage)
                _image = GetComponent<Image>();
            else
                _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        internal void ContinueAnimation()
        {
            if (!string.IsNullOrEmpty(CurrentState))
                InvokeRepeating(nameof(Animate), 0, 1.0f / Framerate / AnimationSpeed);
        }

        internal bool StartAnimation(string state, bool repeated = true)
        {
            CurrentFrame = 0;
            IsRepeated = repeated;
            
            StopAnimation();
            if (SetState(state) == false) return false;
            ContinueAnimation();
            
            AnimationStarted?.Invoke(CurrentState);

            return true;
        }

        internal void StopAnimation()
        {
            CancelInvoke();
            
            ResetAnimationSpeed();
            
            AnimationStopped?.Invoke(CurrentState);
        }

        internal void SetAnimationSpeed(float speed)
        {
            AnimationSpeed = speed;
            
            CancelInvoke();
            ContinueAnimation();
        }

        private bool SetState(string state)
        {
            CurrentState = string.Empty;
            CurrentFrame = 0;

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

        internal void ResetAnimationSpeed()
        {
            AnimationSpeed = 1f;
        }

        private void Animate()
        {
            if (_animations.Count == 0) return;

            if (_isImage)
                _image.sprite = _animations[CurrentState].Frames[CurrentFrame];
            else
            {
                _spriteRenderer.sprite = _animations[CurrentState].Frames[CurrentFrame];
                
                _spriteRenderer.transform.localPosition = _animations[CurrentState].Offset[CurrentFrame];
            }

            FrameChanged?.Invoke(CurrentFrame);
            
            CurrentFrame = CurrentFrame >= _animations[CurrentState].Frames.Count - 1
                ? 0
                : CurrentFrame + 1;

            if (CurrentFrame != 0) return;
            
            if (IsRepeated == false)
                StopAnimation();

            AnimationFinished?.Invoke();
        }
    }
}