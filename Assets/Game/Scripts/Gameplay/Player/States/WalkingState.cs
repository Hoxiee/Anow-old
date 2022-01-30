using Game.Scripts.Core.Settings;
using Game.Scripts.Gameplay.Player.Character;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Gameplay.Player.States
{
    public class WalkingState : State
    {
        public WalkingState(CharacterBehaviour character, StateMachine stateMachine) : base(character, stateMachine)
        {
        }
        
        internal override void Enter()
        {
            base.Enter();
            
            Character.StartAnimation("walk");

            Character.Input.actions["attack"].started += OnAttack;
            Character.Input.actions["dash"].started += OnDash;
            Character.Input.actions["interact"].started += OnInteract;
        }

        internal override void Exit()
        {
            base.Exit();
            
            Character.StopAnimation();
            
            Character.Input.actions["attack"].started -= OnAttack;
            Character.Input.actions["dash"].started -= OnDash;
            Character.Input.actions["interact"].started -= OnInteract;
        }

        internal override void FixedUpdate()
        {
            base.FixedUpdate();
            
            var velocity = Character.Input.actions["walk"].ReadValue<Vector2>();
            
            Character.Rigidbody.velocity =
                velocity * (GameConfig.DefaultSpeedModifier * Character.Stats.Data.Speed);

            if (velocity.x != 0)
            {
                if (velocity.x > 0)
                    Character.FlipRight();
                else
                    Character.FlipLeft();
            }

            if (velocity.magnitude > 0) return;

            StateMachine.ChangeState(Character.StandingState);
        }

        private void OnAttack(InputAction.CallbackContext context)
        {
            Character.Rigidbody.velocity = Vector2.zero;
            StateMachine.ChangeState(Character.AttackState);
        }

        private void OnDash(InputAction.CallbackContext context)
        {
            if (Character.CanDash())
                StateMachine.ChangeState(Character.DashingState);
        }

        private void OnInteract(InputAction.CallbackContext context)
        {
            if (Character.Interaction.NearestObject is null) return;
            
            StateMachine.ChangeState(Character.InteractState);
        }
    }
}
