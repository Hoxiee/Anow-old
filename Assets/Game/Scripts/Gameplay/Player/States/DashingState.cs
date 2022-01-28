using Game.Scripts.Core.Settings;
using Game.Scripts.Gameplay.Player.Character;
using UnityEngine;

namespace Game.Scripts.Gameplay.Player.States
{
    public class DashingState : State
    {
        private float _currentDashingTime = GameConfig.DefaultDashingTime;
        private Vector2 _direction;
        
        public DashingState(CharacterBehaviour character, StateMachine stateMachine) : base(character, stateMachine)
        {
        }
        
        internal override void Enter()
        {
            base.Enter();

            Character.StartAnimation("dash");
            Character.StartTrail();

            _direction = Character.Rigidbody.velocity.normalized.magnitude > 0
                ? Character.Rigidbody.velocity.normalized
                : new Vector2((int)Character.Direction, 0);
            _direction *= Character.Stats.Data.Dash.Length;
        }

        internal override void Exit()
        {
            base.Exit();

            Character.StopAnimation();
            Character.StopTrail();

            Character.UseStamina();
        }

        internal override void FixedUpdate()
        {
            base.FixedUpdate();

            switch (Character.Stats.Data.Dash.Type)
            {
                case CharacterDashType.None:
                    return;
                case CharacterDashType.Dash:
                {
                    Character.Rigidbody.MovePosition(Character.Rigidbody.position + _direction * _currentDashingTime);
                    break;
                }
                case CharacterDashType.DashWithDamage:
                {
                    break;
                }
                default:
                {
                    Debug.LogWarning(Character.Stats.Data.Dash.Type);
                    break;
                }
            }

            if ((_currentDashingTime -= Time.fixedDeltaTime) > 0) return;
            
            _currentDashingTime = GameConfig.DefaultDashingTime;
            Character.Rigidbody.velocity = Vector2.zero;

            StateMachine.ChangeState(Character.Input.actions["walk"].ReadValue<Vector2>().magnitude > 0
                ? Character.WalkingState
                : Character.StandingState);
        }
    }
}
