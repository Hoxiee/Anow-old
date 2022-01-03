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
            
            Character.PixelAnimator.StartAnimation("attack1");
            
            StateMachine.ChangeState(StateMachine.PreviousState);
        }

        internal override void Exit()
        {
            base.Exit();
            
            
        }
    }
}