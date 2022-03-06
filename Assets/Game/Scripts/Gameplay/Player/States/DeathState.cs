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

            Character.Rigidbody.isKinematic = true;

            Character.OnResurrected += OnResurrected;
        }
        
        internal override void Exit()
        {
            base.Exit();
            
            Character.Rigidbody.isKinematic = false;

            Character.OnResurrected -= OnResurrected;
        }

        private void OnResurrected()
        {
            StateMachine.ChangeState(Character.StandingState);
        }
    }
}