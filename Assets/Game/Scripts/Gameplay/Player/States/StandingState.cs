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
            
            Character.PixelAnimator.StartAnimation("idle");

            Character.Input.actions["attack"].started += OnAttack;
            Character.Input.actions["interact"].started += OnInteract;
            Character.Input.actions["dash"].started += OnDash;
            Character.Input.actions["walk"].started += OnWalk;
            Character.Input.actions["walk"].performed += OnWalk;
        }

        internal override void Exit()
        {
            base.Exit();
            
            Character.PixelAnimator.StopAnimation();
            
            Character.Input.actions["attack"].started -= OnAttack;
            Character.Input.actions["interact"].started -= OnInteract;
            Character.Input.actions["dash"].started -= OnDash;
            Character.Input.actions["walk"].started -= OnWalk;
            Character.Input.actions["walk"].performed -= OnWalk;
        }
        
        private void OnAttack(InputAction.CallbackContext context)
        {
            StateMachine.ChangeState(Character.AttackState);
        }

        private void OnInteract(InputAction.CallbackContext context)
        {
            StateMachine.ChangeState(Character.InteractState);
        }

        private void OnDash(InputAction.CallbackContext context)
        {
            StateMachine.ChangeState(Character.DashingState);
        }

        private void OnWalk(InputAction.CallbackContext context)
        {
            StateMachine.ChangeState(Character.WalkingState);
        }
    }
}
