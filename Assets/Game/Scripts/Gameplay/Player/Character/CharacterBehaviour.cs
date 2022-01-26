using System;
using Game.Scripts.Core.Animator;
using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.Gameplay.Entity;
using Game.Scripts.Gameplay.Player.Character.Trail;
using Game.Scripts.Gameplay.Player.States;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Gameplay.Player.Character
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
    public class CharacterBehaviour : MonoBehaviour, IDamageable
    {
        [SerializeField] private CharacterComponent character;
        [Space]
        [SerializeField] private BoxCollider2D triggerPrefab;
        [Space]
        [SerializeField] private Material trailColorMaterial;
        [SerializeField] private GameObject trailShadowPrefab;
        
        #region PRIVATE COMPONENTS
        private readonly StateMachine _stateMachine = new StateMachine();
        private BoxCollider2D _attackTrigger;
        private SpriteRenderer _spriteRenderer;
        private PixelAnimator _pixelAnimator;
        private TrailRenderer _trailColor;
        private ShadowTrail _trailShadow;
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
        internal float Stamina { get; private set; }
        internal float StaminaRegenCooldown { get; private set; }
        internal float AttackChainCooldown { get; private set; }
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
        }

        private void OnDestroy()
        {
            _stateMachine.Destroy();
        }

        private void Update()
        {
            _stateMachine.CurrentState.Update();
        }

        private void FixedUpdate()
        {
            _stateMachine.CurrentState.FixedUpdate();

            if (Hp > 0 && Stats.Data.DefRegen > 0 && Stats.Data.Def > 0 && Def < Stats.Data.Def)
            {
                if ((DefRegenCooldown -= Time.fixedDeltaTime) <= 0)
                {
                    DefRegenCooldown = Stats.Data.DefRegen;
                    Def++;
                    OnStatsChanged?.Invoke();
                }
            }
            
            if (Stats.Data.Dash.Regen > 0 && Stats.Data.Dash.Stamina > 0 && Stamina < Stats.Data.Dash.Stamina)
            {
                if ((StaminaRegenCooldown -= Time.fixedDeltaTime) <= 0)
                {
                    StaminaRegenCooldown = Stats.Data.Dash.Regen;
                    Stamina++;
                    OnStatsChanged?.Invoke();
                }
            }
            
            if (_cooldownBetweenDash > 0)
                _cooldownBetweenDash -= Time.fixedDeltaTime;
        }

        public void Init(CharacterComponent component, PlayerInput input = null)
        {
            character = component;
            Input = input;

            Hp = character.Data.Hp;
            Def = character.Data.Def;
            Stamina = character.Data.Dash.Stamina;
            StaminaRegenCooldown = Stats.Data.Dash.Regen;
            DefRegenCooldown = Stats.Data.DefRegen;

            _attackTrigger = Instantiate(triggerPrefab, transform.position, Quaternion.identity, transform);

            switch (Stats.Visual.Trail)
            {
                case TrailType.None:
                    break;
                case TrailType.Color:
                    _trailColor = gameObject.AddComponent<TrailRenderer>();
                    _trailColor.emitting = false;
                    _trailColor.sortingLayerName = "Player";
                    _trailColor.material = trailColorMaterial;
                    _trailColor.material.SetColor($"_EmissionColor", Stats.Visual.Color);
                    _trailColor.material.color = Stats.Visual.Color;
                    _trailColor.widthMultiplier = Stats.Visual.Width;
                    _trailColor.sortingOrder = -1;
                    _trailColor.time = 0.1f;
                    break;
                case TrailType.Shadows:
                    _trailShadow = gameObject.AddComponent<ShadowTrail>();
                    _trailShadow.emitting = false;
                    _trailShadow.spriteRenderer = _spriteRenderer;
                    _trailShadow.shadowPrefab = trailShadowPrefab;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public void ApplyDamage(float damage)
        {
            if (Hp <= 0) return;
            
            DefRegenCooldown = Stats.Data.DefRegen;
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
            return Stats.Data.Dash.Type != CharacterDashType.None &&
                   Stamina > 0 &&
                   _cooldownBetweenDash <= 0;
        }

        public void Dash()
        {
            Stamina -= 1;
            StaminaRegenCooldown = Stats.Data.Dash.Regen;
            _cooldownBetweenDash = Stats.Data.Dash.Cooldown;
            
            OnStatsChanged?.Invoke();
        }

        public void Heal()
        {
            Hp = Stats.Data.Hp;
            
            OnStatsChanged?.Invoke();
        }

        public void Heal(int count)
        {
            if (!(Hp < Stats.Data.Hp)) return;
            
            if (Stats.Data.Hp - Hp < count)
                Hp += count;
            
            OnStatsChanged?.Invoke();
        }

        public void ResetDef()
        {
            Def = Stats.Data.Def;
            DefRegenCooldown = Stats.Data.DefRegen;
            
            OnStatsChanged?.Invoke();
        }

        public void ResetStamina()
        {
            Stamina = Stats.Data.Dash.Stamina;
            StaminaRegenCooldown = Stats.Data.Dash.Regen;
            _cooldownBetweenDash = 0;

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

        internal void UpdateAttackTrigger(Vector2 trigger, Vector2 offset)
        {
            _attackTrigger.size = trigger;
            _attackTrigger.transform.localPosition = offset;
        }

        internal void StartAnimation(string state)
        {
            if (!_pixelAnimator.StartAnimation(state)) return;

            Collider.size = new Vector2(Collider.size.x, character.CharacterHeight / 100);
            
            _spriteRenderer.size = 
                character.Animations[state].Frames[0].rect.size / character.CharacterPixelHeight * Collider.size.y;

            _spriteRenderer.transform.localPosition = new Vector2(
                _spriteRenderer.transform.localPosition.x * (int)Direction,
                _spriteRenderer.transform.localPosition.y);
        }

        internal void StopAnimation()
        {
            _pixelAnimator.StopAnimation();
        }

        internal void FlipLeft()
        {
            Direction = CharacterDirection.Left;
            transform.localScale = new Vector3(-1, 1, 1);
        }

        internal void FlipRight()
        {
            Direction = CharacterDirection.Right;
            transform.localScale = new Vector3(1, 1, 1);
        }

        internal void StartTrail()
        {
            switch (Stats.Visual.Trail)
            {
                case TrailType.None:
                    return;
                case TrailType.Color:
                    _trailColor.emitting = true;
                    break;
                case TrailType.Shadows:
                    _trailShadow.emitting = true;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        internal void StopTrail()
        {
            switch (Stats.Visual.Trail)
            {
                case TrailType.None:
                    return;
                case TrailType.Color:
                    _trailColor.emitting = false;
                    break;
                case TrailType.Shadows:
                    _trailShadow.emitting = false;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        internal enum CharacterDirection
        {
            Left = -1,
            Right = 1,
        }
    }
}
