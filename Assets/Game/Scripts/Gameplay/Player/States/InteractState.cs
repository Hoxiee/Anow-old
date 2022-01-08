using Game.Scripts.Gameplay.Player.Character;

namespace Game.Scripts.Gameplay.Player.States
{
    public class InteractState : State
    {
        public InteractState(CharacterBehaviour character, StateMachine stateMachine) : base(character, stateMachine)
        {
        }

        internal override void Enter()
        {
            base.Enter();
            
            Character.StartAnimation("interaction");

            Character.Interaction.InteractWithNearestObject();
            
            StateMachine.ChangeState(StateMachine.PreviousState);
        }

        internal override void Exit() 
        {
            base.Exit();
            
            Character.StopAnimation();
        }
    }
}