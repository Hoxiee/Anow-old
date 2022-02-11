using System.Linq;
using Game.Scripts.Core.DataPack;
using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.Gameplay.Player;
using Game.Scripts.UI.Base;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Scripts.UI.CharacterSelectorUI
{
    public class CharacterSelectorMenu : Menu
    {
        [Header("General")]
        [SerializeField] private CharacterVisualization characterVisualizer;

        [Header("Selector list")]
        [SerializeField] private GameObject contentGroup;
        [SerializeField] private CharacterCard characterCardPrefab;
        
        [Header("Character info")]
        [SerializeField] private Text characterNameText;
        [SerializeField] private Text characterDataText;
        [SerializeField] private Text characterWeaponDataText;
        [SerializeField] private Text characterDescriptionText;

        private DataPackStorageSO _dataPackStorage;
        private CharacterComponent _character;
        private PlayerSpawner _playerSpawner;
        private EventSystem _eventSystem;
        private PlayerBehaviour _player;

        protected override void Init()
        {
            _dataPackStorage ??= FindObjectOfType<DataPackLoader>().DataPackStorage;
            _playerSpawner ??= FindObjectOfType<PlayerSpawner>();
            _player ??= FindObjectOfType<PlayerBehaviour>();
            _eventSystem ??= EventSystem.current;
        }

        public override void Show()
        {
            base.Show();
            
            InstantiateCharacterCards();
            
            var cardObject = contentGroup.GetComponentInChildren<CharacterCard>().gameObject;
            if (cardObject != null)
                _eventSystem.SetSelectedGameObject(cardObject);
        }

        public override void Hide()
        {
            base.Hide();
            
            DestroyCharacterCards();
        }

        public void SetCharacter(CharacterComponent character)
        {
            if (_character == character) return;
            
            _character = character;

            characterVisualizer.Init(_character);

            UpdateCharacterInfoUI();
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

            foreach (var character in _dataPackStorage.AllCharacters.OrderBy(ch => ch.Id).ToList())
            {
                Instantiate(characterCardPrefab, contentGroup.transform).Init(character);
            }
        }

        private void DestroyCharacterCards()
        {
            foreach (var characterCard in contentGroup.GetComponentsInChildren<CharacterCard>())
                Destroy(characterCard.gameObject);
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

            var characterWeapon = $"weapon: <color=red>{_character.Attack.Weapon}</color>\n";

            characterWeapon += "damage: [";
            foreach (var sequence in _character.Attack.Sequence.Values)
            {
                characterWeapon += $"{sequence.Damage},";
            }
            characterWeapon += "]\n";

            characterWeaponDataText.text = characterWeapon;

            #endregion

            #region Description
            characterDescriptionText.text = _character.GetLocalizedString("description");
            #endregion
        }
    }
}