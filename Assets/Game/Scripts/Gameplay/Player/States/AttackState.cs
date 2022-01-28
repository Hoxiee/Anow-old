using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.Gameplay.Player.Character;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Gameplay.Player.States
{
    public class AttackState : State
    {
        private CharacterComponent.AttackNumber _attackSequence;
        
        public AttackState(CharacterBehaviour character, StateMachine stateMachine) : base(character, stateMachine)
        {
        }

        internal override void Enter()
        {
            base.Enter();
            
            Character.StartAnimation(_attackSequence.ToString().ToLower());

            Character.Input.actions["attack"].started += OnAttack;
            Character.PixelAnimator.FrameChanged += OnFrameChanged;
            Character.PixelAnimator.AnimationFinished += OnAnimationFinished;
        }

        internal override void Exit()
        {
            base.Exit();
            
            Character.Input.actions["attack"].started -= OnAttack;
            Character.PixelAnimator.FrameChanged -= OnFrameChanged;
            Character.PixelAnimator.AnimationFinished -= OnAnimationFinished;
        }

        private void OnAttack(InputAction.CallbackContext context)
        {
            
        }
        
        private void OnFrameChanged(int frame)
        {
            if (frame == Character.Stats.Attack.Sequence[_attackSequence].Frame - 1)
            {
                Character.AttackBehaviour.Attack(Character.Stats.Attack.Sequence[_attackSequence].Damage);
            }
        }

        private void OnAnimationFinished()
        {
            _attackSequence = Character.Stats.Attack.Sequence.Count - 1 > (int)_attackSequence
                ? _attackSequence + 1
                : 0;
            
            StateMachine.ChangeState(StateMachine.PreviousState);
        }
    }
}