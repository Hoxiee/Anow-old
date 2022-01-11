using System;
using System.Collections.Generic;
using Game.Scripts.Gameplay;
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
        [SerializeField] private Text regenTimerText;

        private PlayerBehaviour _player;
        private readonly List<Image> _imagePool = new List<Image>();

        private void Start()
        {
            _player.OnCharacterChanged += OnCharacterChanged;

            OnCharacterChanged();
        }

        private void OnDestroy()
        {
            _player.OnCharacterChanged -= OnCharacterChanged;
            _player.CurrentCharacter.OnStatsChanged -= OnUpdateDataUI;
        }

        private void Update()
        {
            if (_player != null && _player.CurrentCharacter.Stats.Data.Dash.Type != CharacterDashType.None)
            {
                if (_player.CurrentCharacter.DashRegenCooldown >= _player.CurrentCharacter.Stats.Data.Dash.Regen)
                    regenTimerText.text = string.Empty;
                else
                    regenTimerText.text = $"{_player.CurrentCharacter.DashRegenCooldown:F2}";
            }
        }

        internal void Init(PlayerBehaviour playerBehaviour)
        {
            _player = playerBehaviour;
        }

        private void OnCharacterChanged()
        {
            foreach (var image in _imagePool)
            {
                Destroy(image.transform.parent.gameObject);
            }

            _imagePool.Clear();
            
            if (_player.CurrentCharacter.Stats.Data.Dash.Type != CharacterDashType.None &&
                _player.CurrentCharacter.Stats.Data.Dash.Count > 0)
            {
                dashContent.transform.parent.gameObject.SetActive(true);

                for (var i = 0; i < _player.CurrentCharacter.DashCount; i++)
                {
                    var image = Instantiate(dashBarPrefab, Vector3.zero, Quaternion.identity, dashContent.transform);

                    _imagePool.Add(image.GetComponentInChildren<Image>());
                }

                _player.CurrentCharacter.OnStatsChanged += OnUpdateDashBarUI;
            }
            else
            {
                dashContent.transform.parent.gameObject.SetActive(false);
            }

            _player.CurrentCharacter.OnStatsChanged += OnUpdateDataUI;

            OnUpdateDataUI();
        }

        private void OnUpdateDataUI()
        {
            hpSlider.value = 1 / (_player.CurrentCharacter.Stats.Data.Hp / _player.CurrentCharacter.Hp);
            defSlider.value = 1 / (_player.CurrentCharacter.Stats.Data.Def / _player.CurrentCharacter.Def);

            hpText.text = $"{_player.CurrentCharacter.Hp}/{_player.CurrentCharacter.Stats.Data.Hp}";
            defText.text = $"{_player.CurrentCharacter.Def}/{_player.CurrentCharacter.Stats.Data.Def}";
        }

        private void OnUpdateDashBarUI()
        {
            if (_player.CurrentCharacter.Stats.Data.Dash.Count <= 0 && _imagePool.Count == 0) return;

            for (var i = _imagePool.Count - 1; i >= 0; i--)
            {
                _imagePool[i].gameObject.SetActive(i < _player.CurrentCharacter.DashCount);
            }
        }
    }
}