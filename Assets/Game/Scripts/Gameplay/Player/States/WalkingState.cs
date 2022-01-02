using Game.Scripts.Core.Settings;
using Game.Scripts.Gameplay.Player.Character;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Gameplay.Player.States
{
    public class WalkingState : State
    {
        private Vector2 _velocity;
        
        public WalkingState(CharacterBehaviour character, StateMachine stateMachine) : base(character, stateMachine)
        {
        }
        
        internal override void Enter()
        {
            base.Enter();
            
            Character.PixelAnimator.StartAnimation("walk");

            Character.Input.actions["attack"].started += OnAttack;
            Character.Input.actions["dash"].started += OnDash;
            Character.Input.actions["interact"].started += OnInteract;
        }

        internal override void Exit()
        {
            base.Exit();
            
            Character.PixelAnimator.StopAnimation();
            
            Character.Input.actions["attack"].started -= OnAttack;
            Character.Input.actions["dash"].started -= OnDash;
            Character.Input.actions["interact"].started -= OnInteract;
        }

        internal override void FixedUpdate()
        {
            base.FixedUpdate();
            
            _velocity = Character.Input.actions["walk"].ReadValue<Vector2>();
            
            if (_velocity.x > 0)
                Character.FlipRight();
            else if (_velocity.x < 0)
                Character.FlipLeft();
            
            Character.Rigidbody.velocity =
                _velocity * GameConfig.DefaultSpeedModifier * Character.Character.Data.Speed;
            
            if (_velocity.magnitude > 0) return;

            StateMachine.ChangeState(Character.StandingState);
        }

        private void OnAttack(InputAction.CallbackContext context)
        {
            StateMachine.ChangeState(Character.AttackState);
        }

        private void OnDash(InputAction.CallbackContext context)
        {
            StateMachine.ChangeState(Character.DashingState);
        }

        private void OnInteract(InputAction.CallbackContext context)
        {
            StateMachine.ChangeState(Character.InteractState);
        }
    }
}
