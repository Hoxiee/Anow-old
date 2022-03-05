using System;
using System.Collections;
using Game.Scripts.Core.Mods.Components;
using Game.Scripts.Gameplay.Player.Character;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = System.Random;

namespace Game.Scripts.Gameplay.Player.States
{
    public class AttackState : State
    {
        private CharacterComponent.AttackNumber _attackSequence;
        private bool _inAttackProcess;
        private bool _skipAttack;
        private float _delta;
        
        public AttackState(CharacterBehaviour character, StateMachine stateMachine) : base(character, stateMachine)
        {
        }

        internal override void Enter()
        {
            base.Enter();
            
            StartAttack();

            _inAttackProcess = false;
            _skipAttack = false;

            Character.Input.actions["dash"].started += OnDash;
            Character.Input.actions["attack"].started += OnAttack;
            Character.PixelAnimator.FrameChanged += OnFrameChanged;
            Character.PixelAnimator.AnimationFinished += OnAnimationFinished;
        }

        internal override void Exit()
        {
            base.Exit();
            
            if (_skipAttack == false && Character.gameObject.activeSelf && Character)
                Character.StartCoroutine(WaitingSequenceToContinue());

            Character.Input.actions["dash"].started -= OnDash;
            Character.Input.actions["attack"].started -= OnAttack;
            Character.PixelAnimator.FrameChanged -= OnFrameChanged;
            Character.PixelAnimator.AnimationFinished -= OnAnimationFinished;
        }

        internal override void Update()
        {
            base.Update();

            _delta += Time.deltaTime;
        }

        private void OnAttack(InputAction.CallbackContext context)
        {
            _inAttackProcess = _delta >= Character.PixelAnimator.AnimationDuration * 0.75f;
        }

        private void OnDash(InputAction.CallbackContext context)
        {
            if (Character.CanDash() == false) return;

            _inAttackProcess = false;
            _skipAttack = true;
            _delta = 0;

            float direction;
            if ((direction = Character.Input.actions["walk"].ReadValue<Vector2>().x) != 0)
            {
                if (direction > 0)
                    Character.FlipRight();
                else
                    Character.FlipLeft();
            }

            if (Character.PixelAnimator.CurrentFrame + 1 > Character.Stats.Attack.Sequence[_attackSequence].Frame)
            {
                NextAttackInSequence();
            }

            Character.StopCoroutine(WaitingFinishAttack());
            Character.StopCoroutine(WaitingSequenceToContinue());
            StateMachine.ChangeState(Character.DashingState);
        }

        private void OnFrameChanged(int frame)
        {
            if (frame + 1 == Character.Stats.Attack.Sequence[_attackSequence].Frame)
            {
                var isCritical = new Random().NextDouble() < Character.CriticalChance;
                float damage = Character.Stats.Attack.Sequence[_attackSequence].Damage;
                
                damage = isCritical ? damage + damage * Character.Critical : damage;
                
                Character.AttackBehaviour.Attack((int)damage, isCritical);
            }
        }

        private void OnAnimationFinished()
        {
            if (_skipAttack) return;
            
            NextAttackInSequence();

            if (_inAttackProcess)
                StartAttack();
            else
                Character.StartCoroutine(WaitingFinishAttack());
        }

        private void StartAttack()
        {
            _inAttackProcess = false;

            Character.AttackBehaviour.UpdateTriggers(Character.Stats.Attack.Sequence[_attackSequence].Triggers);

            Character.StartAnimation(_attackSequence.ToString().ToLower(), false);
        }

        private void NextAttackInSequence()
        {
            Character.AttackBehaviour.RemoveTriggers();
            
            _attackSequence = Character.Stats.Attack.Sequence.Count - 1 > (int)_attackSequence
                ? _attackSequence + 1
                : 0;
        }

        private IEnumerator WaitingFinishAttack()
        {
            var time = 0.2f;

            while (time > 0)
            {
                yield return new WaitForFixedUpdate();

                time -= Time.fixedDeltaTime;

                if (_skipAttack)
                    yield break;
                
                if (_inAttackProcess)
                {
                    StartAttack();
                    yield break;
                }
            }

            StateMachine.ChangeState(StateMachine.PreviousState);
        }

        private IEnumerator WaitingSequenceToContinue()
        {
            var timeframe = 1.5f;
            var cachedSequence = _attackSequence;
        
            while (timeframe > 0)
            {
                yield return new WaitForFixedUpdate();
        
                timeframe -= Time.fixedDeltaTime;
        
                if (_attackSequence != cachedSequence)
                    yield break;
            }
        
            _attackSequence = 0;
        }
    }
}