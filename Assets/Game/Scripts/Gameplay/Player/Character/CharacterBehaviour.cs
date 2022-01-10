using System;
using Game.Scripts.Core.Animator;
using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.Gameplay.Entity;
using Game.Scripts.Gameplay.Player.States;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Gameplay.Player.Character
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
    public class CharacterBehaviour : MonoBehaviour, IDamageable
    {
        [SerializeField] private CharacterComponent character;
        
        private readonly StateMachine _stateMachine = new StateMachine();
        private SpriteRenderer _spriteRenderer;
        private PixelAnimator _pixelAnimator;
        private TrailRenderer _trail;

        internal Action OnStatsChanged;
        internal Action OnDeath;

        internal CharacterComponent Stats => character;
        
        internal InteractionHandler Interaction { get; private set; }
        internal CapsuleCollider2D Collider { get; private set; }
        internal Rigidbody2D Rigidbody { get; private set; }
        internal PlayerInput Input { get; private set; }
        internal CharacterDirection Direction { get; private set; } = CharacterDirection.Right;

        #region STATS
        internal float Hp { get; private set; }
        internal float Def { get; private set; }
        internal float DashCount { get; private set; }
        internal float DashCooldown { get; private set; }
        internal float ChainCooldown { get; private set; }
        #endregion

        #region STATES
        internal State StandingState { get; private set; }
        internal State AttackState { get; private set; }
        internal State DashingState { get; private set; }
        internal State InteractState { get; private set; }
        internal State WalkingState { get; private set; }
        #endregion
        
        private void Awake()
        {
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            _pixelAnimator = GetComponentInChildren<PixelAnimator>();
            _trail = GetComponent<TrailRenderer>();

            Interaction = GetComponentInChildren<InteractionHandler>();
            Collider = GetComponent<CapsuleCollider2D>();
            Rigidbody = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            AttackState = new AttackState(this, _stateMachine);
            DashingState = new DashingState(this, _stateMachine);
            InteractState = new InteractState(this, _stateMachine);
            StandingState = new StandingState(this, _stateMachine);
            WalkingState = new WalkingState(this, _stateMachine);

            _pixelAnimator.Init(character.Animations, character.Framerate);
            _stateMachine.Init(StandingState);
            
            OnStatsChanged?.Invoke();

            OnDeath += Log;
        }

        private void Log()
        {
            Debug.LogWarning("Death");   
        }

        private void Update()
        {
            _stateMachine.CurrentState.Update();
        }

        private void FixedUpdate()
        {
            _stateMachine.CurrentState.FixedUpdate();
        }

        private void OnDestroy()
        {
            _stateMachine.Destroy();
        }

        public void Init(CharacterComponent component, PlayerInput input = null)
        {
            character = component;
            Input = input;

            Hp = character.Data.Hp;
            Def = character.Data.Def;
            DashCount = character.Data.DashCount;
        }

        public void ApplyDamage(float damage)
        {
            if (Hp <= 0) return;

            var remainingDamage = 0f;

            if (Def > 0)
            {
                var diff = Def - damage;
                Debug.LogWarning(diff);

                if (diff >= 0)
                {
                    Def -= damage;
                    
                    OnStatsChanged?.Invoke();
                    return;
                }
                
                if (diff < 0)
                {
                    Def = 0;
                    remainingDamage = Math.Abs(diff);
                }
            }

            Debug.Log(remainingDamage);
            if (Def == 0)
            {

                Hp -= remainingDamage > 0
                    ? remainingDamage
                    : damage;
                
                if (Hp <= 0)
                {
                    Hp = 0;
                    OnDeath?.Invoke();
                }
            }

            OnStatsChanged?.Invoke();
        }

        public State CurrentState()
        {
            return _stateMachine.CurrentState;
        }

        public State PreviousState()
        {
            return _stateMachine.PreviousState;
        }

        internal void StartAnimation(string state)
        {
            if (_pixelAnimator.StartAnimation(state))
                _spriteRenderer.size = character.Animations[state].Size;
        }

        internal void StopAnimation()
        {
            _pixelAnimator.StopAnimation();
        }

        internal void FlipLeft()
        {
            Direction = CharacterDirection.Left;
            _spriteRenderer.flipX = true;
        }

        internal void FlipRight()
        {
            Direction = CharacterDirection.Right;
            _spriteRenderer.flipX = false;
        }

        internal void StartTrail() => _trail.emitting = true;
        internal void StopTrail() => _trail.emitting = false;

        internal enum CharacterDirection
        {
            Left = -1,
            Right = 1,
        }
    }
}
