using Game.Scripts.Gameplay.Player.Character;

namespace Game.Scripts.Gameplay.Player.States
{
    public class DeathState : State
    {
        public DeathState(CharacterBehaviour character, StateMachine stateMachine) : base(character, stateMachine)
        {
        }

        internal override void Enter()
        {
            base.Enter();
            
            Character.StartAnimation("die", false);

            Character.OnResurrected += OnResurrected;
        }
        
        internal override void Exit()
        {
            base.Enter();

            Character.OnResurrected -= OnResurrected;
        }

        private void OnResurrected()
        {
            StateMachine.ChangeState(Character.StandingState);
        }
    }
}