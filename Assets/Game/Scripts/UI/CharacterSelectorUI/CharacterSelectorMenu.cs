using System.Linq;
using Game.Scripts.Core.DataPack;
using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.Gameplay;
using Game.Scripts.Gameplay.Player;
using Game.Scripts.UI.Base;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Scripts.UI.CharacterSelectorUI
{
    [RequireComponent(typeof(Animator))]
    public class CharacterSelectorMenu : AbstractMenu
    {
        #region SERIALIZED FIELDS
        [Header("General")]
        [SerializeField] private CharacterVisualization characterVisualizer;

        [Header("Selector list")]
        [SerializeField] private GameObject characterContentGroup;
        [SerializeField] private GameObject characterCardPrefab;

        [Header("Animation list")]
        [SerializeField] private GameObject animationContentGroup;
        [SerializeField] private GameObject animationCardPrefab;
        
        [Header("Character info")]
        [SerializeField] private Text characterNameText;
        [SerializeField] private Text characterDataText;
        [SerializeField] private Text characterWeaponDataText;
        #endregion

        #region PRIVATE FIELDS
        private DataPackStorageSO _dataPackStorage;
        private EventSystem _eventSystem;
        private CharacterComponent _character;
        private PlayerSpawner _playerSpawner;
        private PlayerBehaviour _player;
        #endregion

        protected override void OnAwake()
        {
            _dataPackStorage = FindObjectOfType<DataPackLoader>().DataPackStorage;
            _eventSystem = FindObjectOfType<EventSystem>();
            _playerSpawner = FindObjectOfType<PlayerSpawner>();
            _player = FindObjectOfType<PlayerBehaviour>();
        }

        protected override void OnBeforeMenuOpened()
        {
            InstantiateCharacterCards();
        }

        protected override void OnAfterMenuOpened()
        {
            _eventSystem.SetSelectedGameObject(
                characterContentGroup.GetComponentInChildren<CharacterCard>().gameObject);
        }
        
        protected override void OnAfterMenuClosed()
        {
            DestroyCharacterCards();
            DestroyAnimationCards();
        }

        public void SetAnimation(string newAnimation)
        {
            characterVisualizer.StartAnimation(newAnimation);
        }

        public void SetCharacter(CharacterComponent character)
        {
            if (_character == character) return;
            
            _character = character;

            characterVisualizer.Init(_character);

            DestroyAnimationCards();
            UpdateCharacterInfoUI();
            InstantiateAnimationCards();
        }

        public void SpawnSelectedCharacter()
        {
            if (_player != null)
            {
                _player.ChangeCharacter(_character);
                return;
            }
            
            _playerSpawner.SpawnPlayer();
            _player = FindObjectOfType<PlayerBehaviour>();
            _player.ChangeCharacter(_character);
        }

        private void InstantiateCharacterCards()
        {
            if (_dataPackStorage.AllCharacters.Count == 0) return;

            foreach (var character in _dataPackStorage.AllCharacters.OrderBy(ch => ch.Id))
                Instantiate(characterCardPrefab, characterContentGroup.transform)
                    .GetComponent<CharacterCard>()
                    .Init(character);
        }

        private void InstantiateAnimationCards()
        {
            if (_character.Animations.Count == 0) return;
            
            foreach (var animationCardPair in _character.Animations)
                Instantiate(animationCardPrefab, animationContentGroup.transform)
                    .GetComponent<AnimationCard>()
                    .Init(animationCardPair.Value);
        }

        private void DestroyCharacterCards()
        {
            foreach (var characterCard in characterContentGroup.GetComponentsInChildren<CharacterCard>())
                Destroy(characterCard.gameObject);
        }

        private void DestroyAnimationCards()
        {
            foreach (var animationCard in animationContentGroup.GetComponentsInChildren<AnimationCard>())
                Destroy(animationCard.gameObject);
        }

        private void UpdateCharacterInfoUI()
        {
            #region Name
            characterNameText.text = _character.GetLocalizedString("name");
            #endregion

            #region Data
            var characterData = $"hp: <color=red>{_character.Data.Hp}</color>";
            
            if (_character.Data.Def > 0)
                characterData += $"\n----------------------\n" +
                                 $"def: <color=grey>{_character.Data.Def}</color>\n" +
                                 $"def regen: <color=orange>{_character.Data.DefRegen:F1}</color>s";
            
            characterData += $"\n----------------------\n" +
                             $"speed: <color=lime>{_character.Data.Speed:F1}</color>";
            
            if (_character.Data.Dash.Type != CharacterDashType.None)
                characterData += 
                    $"\n----------------------\n" +
                    $"stamina: <color=cyan>{_character.Data.Dash.Stamina}</color>\n" +
                    $"stamina regen: <color=orange>{_character.Data.Dash.Regen:F1}</color>s\n" +
                    $"dash cooldown: <color=orange>{_character.Data.Dash.Cooldown:F1}</color>s";
            characterDataText.text = characterData;

            characterWeaponDataText.text =
                $"weapon: <color=red>{_character.Attack.Weapon}</color>\n" +
                $"damage: <color=lime>{_character.Attack.Damage}</color>\n" +
                $"attack chain: <color=darkblue>{_character.Attack.Chain}</color>\n" +
                $"chain cooldown: <color=orange>{_character.Attack.ChainCooldown:F1}</color>s";
            #endregion
        }
    }
}