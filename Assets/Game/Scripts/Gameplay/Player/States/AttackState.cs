using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.Gameplay.Player.Character;

namespace Game.Scripts.Gameplay.Player.States
{
    public class AttackState : State
    {
        public AttackState(CharacterBehaviour character, StateMachine stateMachine) : base(character, stateMachine)
        {
        }

        internal override void Enter()
        {
            base.Enter();
            
            Character.StartAnimation("attack1");
            
            Character.AttackBehaviour.Attack(Character.Stats.Attack.Sequence[CharacterComponent.AttackNumber.Attack1].Damage);

            Character.PixelAnimator.AnimationFinished += OnAnimationFinished;
        }

        internal override void Exit()
        {
            base.Exit();
            
            Character.PixelAnimator.AnimationFinished -= OnAnimationFinished;
        }

        private void OnAnimationFinished()
        {
            StateMachine.ChangeState(Character.StandingState);
        }
    }
}