using Game.Scripts.Gameplay.Player.Character;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Gameplay.Player.States
{
    public class StandingState : State
    {
        public StandingState(CharacterBehaviour character, StateMachine stateMachine) : base(character, stateMachine)
        {
        }

        internal override void Enter()
        {
            base.Enter();
            
            Character.StartAnimation("idle");

            Character.Input.actions["attack"].started += OnAttack;
            Character.Input.actions["interact"].started += OnInteract;
            Character.Input.actions["dash"].started += OnDash;
        }

        internal override void Exit()
        {
            base.Exit();

            Character.StopAnimation();
            
            Character.Input.actions["attack"].started -= OnAttack;
            Character.Input.actions["interact"].started -= OnInteract;
            Character.Input.actions["dash"].started -= OnDash;
        }

        internal override void Update()
        {
            base.Update();

            if (Character.Input.actions["walk"].IsPressed())
            {
                StateMachine.ChangeState(Character.WalkingState);
            }
        }

        private void OnAttack(InputAction.CallbackContext context)
        {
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
