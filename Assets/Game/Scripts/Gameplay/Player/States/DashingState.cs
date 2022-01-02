using Game.Scripts.Core.Settings;
using Game.Scripts.Gameplay.Player.Character;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Gameplay.Player.States
{
    public class DashingState : State
    {
        private float _currentDashingTime;
        private bool _walkIsStopped;
        
        public DashingState(CharacterBehaviour character, StateMachine stateMachine) : base(character, stateMachine)
        {
        }
        
        internal override void Enter()
        {
            base.Enter();

            Character.StartTrail();
            Character.PixelAnimator.StartAnimation("dash");

            Character.Input.actions["walk"].started += OnMoveDirectionChanged;
            Character.Input.actions["walk"].canceled += OnMoveCanceled;

            var direction = Character.Rigidbody.velocity.normalized.magnitude > 0
                ? Character.Rigidbody.velocity.normalized
                : new Vector2((int)Character.Direction, 0);
            
            Character.Rigidbody.velocity = 
                direction * GameConfig.DefaultSpeedModifier * (Character.Character.Data.Speed * 3f);

            _walkIsStopped = false;
        }

        internal override void Exit()
        {
            base.Exit();

            Character.StopTrail();
            Character.PixelAnimator.StopAnimation();

            Character.Input.actions["walk"].started -= OnMoveDirectionChanged;
            Character.Input.actions["walk"].canceled -= OnMoveCanceled;
            
            _walkIsStopped = false;
        }

        internal override void FixedUpdate()
        {
            base.FixedUpdate();

            if ((_currentDashingTime += Time.fixedDeltaTime) < GameConfig.DefaultDashingTime) return;

            _currentDashingTime = 0f;
            Character.Rigidbody.velocity = Vector2.zero;

            if (StateMachine.PreviousState == Character.WalkingState && _walkIsStopped)
                StateMachine.ChangeState(Character.StandingState);
            else
                StateMachine.ChangeState(StateMachine.PreviousState);
        }

        private void OnMoveDirectionChanged(InputAction.CallbackContext context)
        {
            // TODO: Add 
        }
        
        private void OnMoveCanceled(InputAction.CallbackContext context)
        {
            _walkIsStopped = true;
        }
    }
}
