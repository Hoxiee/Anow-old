using System;
using Game.Scripts.Core.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.HUD
{
    public class FpsCounter : MonoBehaviour
    {
        [SerializeField] private Text counterText;
        [SerializeField] private float refreshRate = 1f;

        private void Awake()
        {
            OnCounterUpdated();
        }

        private void Start()
        {
            GameConfig.Settings.FPSCounterUpdated += OnCounterUpdated;
        }

        private void OnDestroy()
        {
            GameConfig.Settings.FPSCounterUpdated -= OnCounterUpdated;
        }

        private void OnCounterUpdated()
        {
            CancelInvoke();
            
            gameObject.SetActive(GameConfig.Settings.FPSEnabled);
            
            if (gameObject.activeSelf)
                InvokeRepeating(nameof(VisualizeFPS), 1, refreshRate);
        }

        private void VisualizeFPS()
        {
            var fps = (int)(1f / Time.unscaledDeltaTime);
            var fpsColor = (fps < 29 ? (fps < 14 ? "red" : "orange") : "lime");
            counterText.text = $"<color={fpsColor}>{fps}</color>";
        }
    }
}