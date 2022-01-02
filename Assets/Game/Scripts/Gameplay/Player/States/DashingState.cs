using System;
using Game.Scripts.Core.Settings;
using Game.Scripts.Gameplay.Player.Character;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Gameplay.Player.States
{
    public class DashingState : State
    {
        private float _currentDashingTime;
        
        public DashingState(CharacterBehaviour character, StateMachine stateMachine) : base(character, stateMachine)
        {
        }
        
        internal override void Enter()
        {
            base.Enter();

            Character.StartTrail();
            Character.PixelAnimator.StartAnimation("dash");

            var direction = Character.Rigidbody.velocity.normalized.magnitude > 0
                ? Character.Rigidbody.velocity.normalized
                : new Vector2((int)Character.Direction, 0);
            
            Character.Rigidbody.velocity = 
                direction * GameConfig.DefaultSpeedModifier * (Character.Character.Data.Speed * 3f);
        }

        internal override void Exit()
        {
            base.Exit();

            Character.StopTrail();
            Character.PixelAnimator.StopAnimation();
        }

        internal override void FixedUpdate()
        {
            base.FixedUpdate();

            if ((_currentDashingTime += Time.fixedDeltaTime) < GameConfig.DefaultDashingTime) return;

            _currentDashingTime = 0f;
            Character.Rigidbody.velocity = Vector2.zero;

            StateMachine.ChangeState(Character.Input.actions["walk"].ReadValue<Vector2>().magnitude > 0
                ? Character.WalkingState
                : Character.StandingState);
        }
    }
}
