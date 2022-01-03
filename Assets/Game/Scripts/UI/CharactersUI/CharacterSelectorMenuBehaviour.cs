using System.Collections;
using System.Linq;
using Game.Scripts.Core.DataPack;
using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.Gameplay.Player.Character;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Scripts.UI.CharactersUI
{
    [RequireComponent(typeof(Animator))]
    public class CharacterSelectorMenuBehaviour : MonoBehaviour
    {
        [SerializeField] private DataPackStorageSO packStorageSO;

        [Header("General")]
        [SerializeField] private CharacterVisualizeBehaviour characterVisualizer;

        [Header("Selector list")]
        [SerializeField] private GameObject contentGroup;
        [SerializeField] private GameObject cardPrefab;

        [Header("Character info")]
        [SerializeField] private Text characterNameText;
        [SerializeField] private Text characterDataText;
        [SerializeField] private Text characterWeaponDataText;

        private Animator _animator;
        private EventSystem _eventSystem;
        private CharacterSpawnerBehaviour _characterSpawner;
        private CharacterComponent _character;
        private static readonly int IsOpen = Animator.StringToHash("IsOpen");

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _characterSpawner = FindObjectOfType<CharacterSpawnerBehaviour>();
            _eventSystem = FindObjectOfType<EventSystem>();
        }
        
        public void OpenMenu()
        {
            if (gameObject.activeSelf) return;
            
            gameObject.SetActive(true);
            StartCoroutine(OpenMenuWithAnimation());
        }

        public void CloseMenu()
        {
            if (!gameObject.activeSelf) return;
            
            StartCoroutine(CloseMenuWithAnimation());
        }

        private IEnumerator OpenMenuWithAnimation()
        {
            InstantiateSelectorCardUI();
            _animator.SetBool(IsOpen, true);
            
            yield return new WaitForSeconds(_animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
            
            _eventSystem.SetSelectedGameObject(
                contentGroup.GetComponentInChildren<CharacterSelectorCardBehaviour>().gameObject);
        }

        private IEnumerator CloseMenuWithAnimation()
        {
            _animator.SetBool(IsOpen, false);
            
            yield return new WaitForSeconds(_animator.GetCurrentAnimatorStateInfo(0).length);

            DestroySelectorCardUI();
            gameObject.SetActive(false);
        }

        public void SpawnSelectedCharacter()
        {
            _characterSpawner.Spawn(_character);
        }

        public void SetCharacter(CharacterComponent character)
        {
            _character = character;
            
            UpdateCharacterInfoUI();
            characterVisualizer.StartVisualization(_character);
        }

        private void InstantiateSelectorCardUI()
        {
            if (packStorageSO.AllCharacters.Count == 0) return;

            foreach (var character in packStorageSO.AllCharacters.OrderBy(ch => ch.Id))
                Instantiate(cardPrefab, contentGroup.transform)
                    .GetComponent<CharacterSelectorCardBehaviour>()
                    .Init(character);
        }

        private void DestroySelectorCardUI()
        {
            foreach (var character in contentGroup.GetComponentsInChildren<CharacterSelectorCardBehaviour>())
                Destroy(character.gameObject);
        }

        private void UpdateCharacterInfoUI()
        {
            #region Name
            characterNameText.text = _character.GetLocalizedString("name");
            #endregion

            #region Data
            characterDataText.text =
                $"hp: <color=red>{_character.Data.Hp}</color>\n" +
                $"def: <color=grey>{_character.Data.Def}</color>\n" +
                $"speed: <color=lime>{_character.Data.Speed:F1}</color>\n" +
                $"dash count: <color=lime>{_character.Data.DashCount}</color>";

            characterWeaponDataText.text =
                $"weapon: <color=red>{_character.Attack.Weapon}</color>\n" +
                $"damage: <color=lime>{_character.Attack.Damage}</color>\n" +
                $"attack chain: <color=orange>{_character.Attack.Chain}</color>\n" +
                $"chain cooldown: <color=orange>{_character.Attack.ChainCooldown}</color>";
            #endregion
        }
    }
}