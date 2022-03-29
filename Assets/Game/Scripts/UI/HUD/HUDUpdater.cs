using System.Collections.Generic;
using Game.Scripts.Core.Mods.Components;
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
        [SerializeField] private GameObject dashBar;
        [SerializeField] private GameObject dashContent;
        [SerializeField] private GameObject dashBarTemplate;
        [SerializeField] private Text regenTimerText;

        private PlayerBehaviour _player;
        private float _defaultDashBarPositionY;
        private float _defaultDefSliderPositionY;
        private float _defaultDashBarSizeX;
        private float _defaultDefSliderSizeX;
        private readonly List<Image> _dashBarImagePool = new List<Image>();

        private void Start()
        {
            var dashBarRect = dashBar.GetComponent<RectTransform>();
            var defSliderRect = defSlider.GetComponent<RectTransform>();
            
            _defaultDashBarPositionY = dashBarRect.anchoredPosition.y;
            _defaultDefSliderPositionY = defSliderRect.anchoredPosition.y;
            _defaultDashBarSizeX = dashBarRect.sizeDelta.x;
            _defaultDefSliderSizeX = defSliderRect.sizeDelta.x;

            _player.CharacterChanged += OnCharacterChanged;

            OnCharacterChanged();
        }

        private void OnDestroy()
        {
            _player.CharacterChanged -= OnCharacterChanged;
            _player.CurrentCharacter.OnStatsChanged -= OnUpdateDataUI;
        }

        private void Update()
        {
            if (_player != null && _player.CurrentCharacter.Stats.Data.Dash.Type != CharacterComponent.CharacterDashType.None)
            {
                if (_player.CurrentCharacter.StaminaRegenCooldown >= _player.CurrentCharacter.Stats.Data.Dash.Regen)
                    regenTimerText.text = string.Empty;
                else
                    regenTimerText.text = $"{_player.CurrentCharacter.StaminaRegenCooldown:F2}";
            }
        }

        internal void Init(PlayerBehaviour playerBehaviour)
        {
            _player = playerBehaviour;
        }

        private void OnCharacterChanged()
        {
            AdjustDashAndDefBarsIfExists();
            FillDashBarsIfExists();

            _player.CurrentCharacter.OnStatsChanged += OnUpdateDataUI;

            OnUpdateDataUI();
        }

        private void OnUpdateDataUI()
        {
            hpSlider.maxValue = _player.CurrentCharacter.Stats.Data.Hp;
            hpSlider.value = _player.CurrentCharacter.Hp;
            hpText.text = $"{_player.CurrentCharacter.Hp}/{_player.CurrentCharacter.Stats.Data.Hp}";

            if (_player.CurrentCharacter.Stats.Data.Def > 0)
            {
                defSlider.maxValue = _player.CurrentCharacter.Stats.Data.Def;
                defSlider.value = _player.CurrentCharacter.Def;
                defText.text = $"{_player.CurrentCharacter.Def}/{_player.CurrentCharacter.Stats.Data.Def}";
            }
        }

        private void OnUpdateDashBarUI()
        {
            if (_player.CurrentCharacter.Stats.Data.Dash.Stamina <= 0 && _dashBarImagePool.Count == 0) return;

            for (var i = _dashBarImagePool.Count - 1; i >= 0; i--)
            {
                _dashBarImagePool[i].gameObject.SetActive(i < _player.CurrentCharacter.Stamina);
            }
        }

        #region ON CHARACTER CHANGED METHODS
        private void AdjustDashAndDefBarsIfExists()
        {
            var bar = dashBar.GetComponent<RectTransform>();
            
            if (_player.CurrentCharacter.Stats.Data.Def > 0)
            {
                bar.anchoredPosition = new Vector2(bar.anchoredPosition.x, _defaultDashBarPositionY);
                bar.sizeDelta = new Vector2(_defaultDashBarSizeX, bar.sizeDelta.y);
                
                defSlider.gameObject.SetActive(true);
            }
            else
            {
                bar.anchoredPosition = new Vector2(bar.anchoredPosition.x, _defaultDefSliderPositionY);
                bar.sizeDelta = new Vector2(_defaultDefSliderSizeX, bar.sizeDelta.y);

                defSlider.gameObject.SetActive(false);
            }
        }

        private void FillDashBarsIfExists()
        {
            foreach (var image in _dashBarImagePool)
            {
                Destroy(image.transform.parent.gameObject);
            }
            _dashBarImagePool.Clear();
            
            if (_player.CurrentCharacter.Stats.Data.Dash.Type != CharacterComponent.CharacterDashType.None &&
                _player.CurrentCharacter.Stats.Data.Dash.Stamina > 0)
            {
                dashContent.transform.parent.gameObject.SetActive(true);

                for (var i = 0; i < _player.CurrentCharacter.Stamina; i++)
                {
                    var barObject = Instantiate(dashBarTemplate, Vector3.zero, Quaternion.identity, dashContent.transform);

                    barObject.SetActive(true);
                    _dashBarImagePool.Add(barObject.GetComponentInChildren<Image>());
                }

                _player.CurrentCharacter.OnStatsChanged += OnUpdateDashBarUI;
            }
            else
            {
                dashContent.transform.parent.gameObject.SetActive(false);
            }
        }
        #endregion
    }
}