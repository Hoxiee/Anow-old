using Game.Scripts.Core.Animator;
using Game.Scripts.Core.Settings;
using Game.Scripts.Gameplay.Player.Character;
using UnityEngine;

namespace Game.Scripts.Gameplay.Player.States
{
    public class DashingState : State
    {
        private float _currentDashingTime;
        private Vector2 _direction;
        
        public DashingState(CharacterBehaviour character, StateMachine stateMachine) : base(character, stateMachine)
        {
        }
        
        internal override void Enter()
        {
            base.Enter();

            if (Character.Stats.Visual.Trail == TrailType.Color)
                Character.StartTrail();
            
            Character.StartAnimation("dash");

            _direction = Character.Rigidbody.velocity.normalized.magnitude > 0
                ? Character.Rigidbody.velocity.normalized
                : new Vector2((int)Character.Direction, 0);
            _direction *= Character.Stats.Data.Dash.Length;
        }

        internal override void Exit()
        {
            base.Exit();

            if (Character.Stats.Visual.Trail == TrailType.Color)
                Character.StopTrail();
            
            Character.StopAnimation();

            Character.Dash();
        }

        internal override void FixedUpdate()
        {
            base.FixedUpdate();

            switch (Character.Stats.Data.Dash.Type)
            {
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

            if ((_currentDashingTime += Time.fixedDeltaTime) < GameConfig.DefaultDashingTime) return;
                    
            _currentDashingTime = 0f;
            Character.Rigidbody.velocity = Vector2.zero;
            
            StateMachine.ChangeState(Character.Input.actions["walk"].ReadValue<Vector2>().magnitude > 0
                ? Character.WalkingState
                : Character.StandingState);
        }
    }
}
