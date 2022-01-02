using Game.Scripts.Core.Animator;
using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.Gameplay.Player.States;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Gameplay.Player.Character
{
    public class CharacterBehaviour : MonoBehaviour 
    {
        [SerializeField] private CharacterComponent character;
        
        private readonly StateMachine _stateMachine = new StateMachine();
        private PixelAnimator _pixelAnimator;
        private SpriteRenderer _spriteRenderer;
        private PlayerInput _input;
        private TrailRenderer _trail;

        internal PixelAnimator PixelAnimator => _pixelAnimator;
        internal PlayerInput Input => _input;
        internal CharacterComponent Character => character;

        
        internal Rigidbody2D Rigidbody { get; private set; }
        internal State StandingState { get; private set; }
        internal State AttackState { get; private set; }
        internal State DashingState { get; private set; }
        internal State InteractState { get; private set; }
        internal State WalkingState { get; private set; }
        internal CharacterDirection Direction { get; private set; }

        private void Start()
        {
            _pixelAnimator = GetComponentInChildren<PixelAnimator>();
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            _input = GetComponent<PlayerInput>();
            _trail = GetComponent<TrailRenderer>();
            Rigidbody = GetComponent<Rigidbody2D>();
            
            StandingState = new StandingState(this, _stateMachine);
            AttackState = new AttackState(this, _stateMachine);
            DashingState = new DashingState(this, _stateMachine);
            InteractState = new InteractState(this, _stateMachine);
            WalkingState = new WalkingState(this, _stateMachine);

            _pixelAnimator.Init(character.Animations);
            _stateMachine.Init(StandingState);
        }

        private void Update()
        {
            _stateMachine.CurrentState.Update();
        }

        private void FixedUpdate()
        {
            _stateMachine.CurrentState.FixedUpdate();
        }

        public void Init(CharacterComponent component)
        {
            character = component;
        }

        public State CurrentState()
        {
            return _stateMachine.CurrentState;
        }

        protected internal void FlipLeft()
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
