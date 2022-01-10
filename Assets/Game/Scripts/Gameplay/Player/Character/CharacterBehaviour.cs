using System;
using Game.Scripts.Core.Animator;
using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.Core.Settings;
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
        
        #region PRIVATE COMPONENTS
        private readonly StateMachine _stateMachine = new StateMachine();
        private SpriteRenderer _spriteRenderer;
        private PixelAnimator _pixelAnimator;
        private TrailRenderer _trail;
        #endregion

        #region ACTIONS
        internal Action OnStatsChanged;
        internal Action OnDeath;
        #endregion

        #region INTERNAL COMPONENTS
        internal CharacterComponent Stats => character;
        
        internal InteractionHandler Interaction { get; private set; }
        internal CapsuleCollider2D Collider { get; private set; }
        internal Rigidbody2D Rigidbody { get; private set; }
        internal PlayerInput Input { get; private set; }
        internal CharacterDirection Direction { get; private set; } = CharacterDirection.Right;
        #endregion

        #region DATA
        internal float Hp { get; private set; }
        internal float Def { get; private set; }
        internal float DefRegenCooldown { get; private set; }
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
        
        #region PRIVATE FIELDS
        private float _cooldownBetweenDash;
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

            OnDeath += Test;
        }

        private void Test()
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

            if (Def < Stats.Data.Def)
            {
                Debug.LogWarning(DefRegenCooldown);
                if ((DefRegenCooldown -= Time.fixedDeltaTime) <= 0)
                {
                    DefRegenCooldown = Stats.Data.DefRegen <= 0 ? GameConfig.DefaultDefRegen : Stats.Data.DefRegen;
                    Def++;
                    OnStatsChanged?.Invoke();
                }
            }
            
            if (DashCount < Stats.Data.DashCount)
            {
                if ((DashCooldown -= Time.fixedDeltaTime) <= 0)
                {
                    DashCooldown = Stats.Data.DashCooldown;
                    DashCount++;
                    OnStatsChanged?.Invoke();
                }
            }
            
            if (_cooldownBetweenDash > 0)
                _cooldownBetweenDash -= Time.fixedDeltaTime;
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
            DefRegenCooldown = Stats.Data.DefRegen <= 0 ? GameConfig.DefaultDefRegen : Stats.Data.DefRegen;
            DashCount = character.Data.DashCount;
        }

        public void ApplyDamage(float damage)
        {
            if (Hp <= 0) return;
            
            DefRegenCooldown = Stats.Data.DefRegen <= 0 ? GameConfig.DefaultDefRegen : Stats.Data.DefRegen;
            DefRegenCooldown *= 1.25f;
            
            var remainingDamage = 0f;

            if (Def > 0)
            {
                var diff = Def - damage;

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

        public bool CanDash()
        {
            return Stats.Data.DashType != CharacterDashType.None &&
                   DashCount > 0 &&
                   _cooldownBetweenDash <= 0;
        }

        public void Dash()
        {
            DashCount -= 1;
            DashCooldown = Stats.Data.DashCooldown;
            _cooldownBetweenDash = GameConfig.DefaultCooldownDash;
            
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
