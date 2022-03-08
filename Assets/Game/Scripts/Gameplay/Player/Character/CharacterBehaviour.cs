using System;
using Game.Scripts.Core.Animator;
using Game.Scripts.Core.Mods.Components;
using Game.Scripts.Gameplay.Entity;
using Game.Scripts.Gameplay.Player.Character.Attack;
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
        [SerializeField] private Material trailColorMaterial;
        [SerializeField] private GameObject trailShadowPrefab;

        #region PRIVATE COMPONENTS
        private readonly StateMachine _stateMachine = new StateMachine();
        private SpriteRenderer _spriteRenderer;
        private TrailRenderer _trailColor;
        private ShadowTrail _trailShadow;
        #endregion

        #region ACTIONS
        internal Action OnStatsChanged;
        internal Action OnDeath, OnResurrected;
        #endregion

        #region INTERNAL COMPONENTS
        internal CharacterComponent Stats => character;
        
        internal AttackBehaviour AttackBehaviour { get; private set; }
        internal InteractionHandler Interaction { get; private set; }
        internal PixelAnimator PixelAnimator { get; private set; }
        internal CapsuleCollider2D Collider { get; private set; }
        internal Rigidbody2D Rigidbody { get; private set; }
        internal PlayerInput Input { get; private set; }
        internal CharacterDirection Direction { get; private set; } = CharacterDirection.Right;
        #endregion

        #region DATA
        internal int Hp { get; private set; }
        internal int Def { get; private set; }
        internal float DefRegenCooldown { get; private set; }
        internal int Stamina { get; private set; }
        internal float StaminaRegenCooldown { get; private set; }
        internal float DamageModifier { get; private set; }
        internal float Critical { get; private set; }
        internal float CriticalChance { get; private set; }
        #endregion

        #region STATES
        internal State AttackState { get; private set; }
        internal State DashingState { get; private set; }
        internal State DeathState { get; private set; }
        internal State InteractState { get; private set; }
        internal State StandingState { get; private set; }
        internal State WalkingState { get; private set; }
        #endregion

        #region PRIVATE FIELDS
        private float _cooldownBetweenDash;
        #endregion
        
        private void Awake()
        {
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            PixelAnimator = GetComponentInChildren<PixelAnimator>();

            AttackBehaviour = GetComponentInChildren<AttackBehaviour>();
            Interaction = GetComponentInChildren<InteractionHandler>();
            Collider = GetComponent<CapsuleCollider2D>();
            Rigidbody = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            AttackState = new AttackState(this, _stateMachine);
            DashingState = new DashingState(this, _stateMachine);
            DeathState = new DeathState(this, _stateMachine);
            InteractState = new InteractState(this, _stateMachine);
            StandingState = new StandingState(this, _stateMachine);
            WalkingState = new WalkingState(this, _stateMachine);

            PixelAnimator.Init(character.Animations);
            _stateMachine.Init(StandingState);
            
            OnStatsChanged?.Invoke();
        }

        private void OnDestroy()
        {
            _stateMachine.Destroy();
            StopAllCoroutines();
        }

        private void Update()
        {
            _stateMachine.CurrentState.Update();

            if (_stateMachine.CurrentState != WalkingState && _stateMachine.CurrentState != DashingState)
            {
                Rigidbody.velocity = Vector2.zero;
            }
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
            
            if (Hp > 0 && Stats.Data.Dash.Regen > 0 && Stats.Data.Dash.Stamina > 0 && Stamina < Stats.Data.Dash.Stamina)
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

        public void Init(CharacterComponent component)
        {
            character = component;

            Hp = character.Data.Hp;
            Def = character.Data.Def;
            Stamina = character.Data.Dash.Stamina;
            StaminaRegenCooldown = Stats.Data.Dash.Regen;
            DefRegenCooldown = Stats.Data.DefRegen;
            Critical = Stats.Attack.Critical;
            CriticalChance = Stats.Attack.CriticalChance;

            switch (Stats.Visual.Trail)
            {
                case CharacterComponent.TrailType.None:
                    break;
                case CharacterComponent.TrailType.Color:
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
                case CharacterComponent.TrailType.Shadows:
                    _trailShadow = gameObject.AddComponent<ShadowTrail>();
                    _trailShadow.emitting = false;
                    _trailShadow.spriteRenderer = _spriteRenderer;
                    _trailShadow.shadowPrefab = trailShadowPrefab;
                    _trailShadow.color = Stats.Visual.Color;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public void SetInput(PlayerInput input)
        {
            Input = input;
        }

        public void ApplyDamage(int damage, bool isCritical = false)
        {
            if (Hp <= 0) return;
            
            DefRegenCooldown = Stats.Data.DefRegen;
            DefRegenCooldown *= 1.25f;
            
            var remainingDamage = 0;

            if (Def > 0)
            {
                var diff = Def - damage;

                if (diff >= 0)
                {
                    Def -= damage;
                    
                    OnStatsChanged?.Invoke();
                    return;
                }

                Def = 0;
                remainingDamage = Math.Abs(diff);
            }

            if (Def == 0)
            {
                Hp -= remainingDamage > 0
                    ? remainingDamage
                    : damage;
                
                if (Hp <= 0)
                {
                    Hp = 0;
                    Death();
                }
            }

            OnStatsChanged?.Invoke();
        }

        public bool CanDash()
        {
            return Stats.Data.Dash.Type != CharacterComponent.CharacterDashType.None &&
                   Stamina > 0 &&
                   _cooldownBetweenDash <= 0;
        }

        public void UseStamina()
        {
            Stamina -= 1;
            StaminaRegenCooldown = Stats.Data.Dash.Regen;
            _cooldownBetweenDash = Stats.Data.Dash.Cooldown;
            
            OnStatsChanged?.Invoke();
        }

        private void Death()
        {
            Stamina = 0;
            StaminaRegenCooldown = Stats.Data.Dash.Regen;
            
            OnStatsChanged?.Invoke();
            
            _stateMachine.ChangeState(DeathState);

            OnDeath?.Invoke();
        }

        public void Resurrect()
        {
            if (_stateMachine.CurrentState == DeathState)
            {
                Heal();
                OnResurrected?.Invoke();
            }
        }

        public void Heal()
        {
            Hp = Stats.Data.Hp;
            
            OnStatsChanged?.Invoke();
        }

        public void Heal(int count)
        {
            if (Hp >= Stats.Data.Hp) return;
            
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

        internal void StartAnimation(string state, bool repeat = true)
        {
            if (!PixelAnimator.StartAnimation(state, repeat)) return;

            Collider.size = new Vector2(Collider.size.x, character.CharacterHeight / 100);
            
            _spriteRenderer.size = 
                character.Animations[state].Frames[0].rect.size / character.CharacterPixelHeight * Collider.size.y;

            _spriteRenderer.transform.localPosition = new Vector2(
                _spriteRenderer.transform.localPosition.x * (int)Direction,
                _spriteRenderer.transform.localPosition.y);
        }

        internal void StopAnimation()
        {
            PixelAnimator.StopAnimation();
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
                case CharacterComponent.TrailType.None:
                    return;
                case CharacterComponent.TrailType.Color:
                    _trailColor.emitting = true;
                    break;
                case CharacterComponent.TrailType.Shadows:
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
                case CharacterComponent.TrailType.None:
                    return;
                case CharacterComponent.TrailType.Color:
                    _trailColor.emitting = false;
                    break;
                case CharacterComponent.TrailType.Shadows:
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
