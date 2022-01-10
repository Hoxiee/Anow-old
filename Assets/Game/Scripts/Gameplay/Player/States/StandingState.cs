using Game.Scripts.Gameplay.Player.Character;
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
            Character.Input.actions["walk"].started += OnWalk;
        }

        internal override void Exit()
        {
            base.Exit();
            
            Character.StopAnimation();
            
            Character.Input.actions["attack"].started -= OnAttack;
            Character.Input.actions["interact"].started -= OnInteract;
            Character.Input.actions["dash"].started -= OnDash;
            Character.Input.actions["walk"].started -= OnWalk;
        }
        
        private void OnAttack(InputAction.CallbackContext context)
        {
            StateMachine.ChangeState(Character.AttackState);
        }

        private void OnDash(InputAction.CallbackContext context)
        {
            if (Character.DashCount > 0 && Character.DashCooldownIsOver())
                StateMachine.ChangeState(Character.DashingState);
        }

        private void OnInteract(InputAction.CallbackContext context)
        {
            if (Character.Interaction.NearestObject is null) return;
            
            StateMachine.ChangeState(Character.InteractState);
        }

        private void OnWalk(InputAction.CallbackContext context)
        {
            StateMachine.ChangeState(Character.WalkingState);
        }
    }
}
