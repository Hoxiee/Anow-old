using Game.Scripts.Gameplay.Player.Character;
using UnityEngine;

namespace Game.Scripts.Gameplay.Player
{
    public abstract class State
    {
        protected CharacterBehaviour Character;
        protected StateMachine StateMachine;

        protected State(CharacterBehaviour character, StateMachine stateMachine)
        {
            Character = character;
            StateMachine = stateMachine;
        }

        internal virtual void Enter() {}
        internal virtual void Exit() {}
        internal virtual void Update() {}
        internal virtual void FixedUpdate() {}
    }
}
