using Game.Scripts.Gameplay.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.HUD
{
    public class HUDUpdater : MonoBehaviour
    {
        [SerializeField] private Slider hpSlider;
        [SerializeField] private Text hpText;
        [Space]
        [SerializeField] private Slider defSlider;
        [SerializeField] private Text defText;
        
        private PlayerBehaviour _player;

        private void Start()
        {
            _player.OnCharacterChanged += OnUpdateUI;
            _player.CurrentCharacter.OnStatsChanged += OnUpdateUI;
        }

        private void OnDestroy()
        {
            _player.OnCharacterChanged -= OnUpdateUI;
            _player.CurrentCharacter.OnStatsChanged -= OnUpdateUI;
        }

        internal void Init(PlayerBehaviour playerBehaviour)
        {
            _player = playerBehaviour;
        }

        private void OnUpdateUI()
        {
            hpSlider.value = 1 / (_player.CurrentCharacter.Stats.Data.Hp / _player.CurrentCharacter.Hp);
            defSlider.value = 1 / (_player.CurrentCharacter.Stats.Data.Def / _player.CurrentCharacter.Def);

            hpText.text = $"{_player.CurrentCharacter.Hp}/{_player.CurrentCharacter.Stats.Data.Hp}";
            defText.text = $"{_player.CurrentCharacter.Def}/{_player.CurrentCharacter.Stats.Data.Def}";
        }
    }
}