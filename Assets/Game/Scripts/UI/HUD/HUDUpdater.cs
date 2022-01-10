using System.Collections.Generic;
using Game.Scripts.Gameplay.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.HUD
{
    public class HUDUpdater : MonoBehaviour
    {
        [Header("Health")]
        [SerializeField] private Slider hpSlider;
        [SerializeField] private Text hpText;
        [Header("Defence")]
        [SerializeField] private Slider defSlider;
        [SerializeField] private Text defText;
        [Header("Dash")]
        [SerializeField] private GameObject dashContent;
        [SerializeField] private GameObject dashBarPrefab;

        private PlayerBehaviour _player;
        [SerializeField] private List<Image> _imagePool = new List<Image>();

        private void Start()
        {
            _player.OnCharacterChanged += OnCharacterChanged;

            OnCharacterChanged();
        }

        private void OnDestroy()
        {
            _player.OnCharacterChanged -= OnCharacterChanged;
            _player.CurrentCharacter.OnStatsChanged -= OnUpdateUI;
        }

        internal void Init(PlayerBehaviour playerBehaviour)
        {
            _player = playerBehaviour;
        }

        private void OnCharacterChanged()
        {
            if (_player.CurrentCharacter.Stats.Data.DashCount > 0)
            {
                foreach (var image in _imagePool)
                {
                    Destroy(image.transform.parent.gameObject);
                }

                _imagePool.Clear();

                for (var i = 0; i < _player.CurrentCharacter.DashCount; i++)
                {
                    var image = Instantiate(dashBarPrefab, Vector3.zero, Quaternion.identity, dashContent.transform);

                    _imagePool.Add(image.GetComponentInChildren<Image>());
                }
            }

            _player.CurrentCharacter.OnStatsChanged += OnUpdateUI;
            
            OnUpdateUI();
        }

        private void OnUpdateUI()
        {
            hpSlider.value = 1 / (_player.CurrentCharacter.Stats.Data.Hp / _player.CurrentCharacter.Hp);
            defSlider.value = 1 / (_player.CurrentCharacter.Stats.Data.Def / _player.CurrentCharacter.Def);

            hpText.text = $"{_player.CurrentCharacter.Hp}/{_player.CurrentCharacter.Stats.Data.Hp}";
            defText.text = $"{_player.CurrentCharacter.Def}/{_player.CurrentCharacter.Stats.Data.Def}";
            
            if (_player.CurrentCharacter.Stats.Data.DashCount <= 0 && _imagePool.Count == 0) return;

            for (var i = _imagePool.Count - 1; i >= 0; i--)
            {
                _imagePool[i].gameObject.SetActive(i < _player.CurrentCharacter.DashCount);
            }
        }
    }
}