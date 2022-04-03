using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts._DEBUG_
{
    public class ConsoleBehaviour : MonoBehaviour
    {
        [SerializeField] private bool logging;
        
        [Header("General")]
        [SerializeField] private RectTransform console;
        [Space]
        [SerializeField] private Text consoleLogText;

        [Header("Info")]
        [SerializeField] private List<string> _logLines = new List<string>();

        public bool Logging => logging;

        private bool _logUpdated;

        private void Awake()
        {
            Application.logMessageReceived += ConsoleLog;
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= ConsoleLog;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.LeftAlt))
            {
                ToggleConsole();
            }

            if (_logUpdated)
            {
                _logUpdated = false;

                var logString = new StringBuilder();
                _logLines.ForEach(x => logString.AppendLine($"{x}"));
                consoleLogText.text = logString.ToString();
            }
        }

        public void ToggleConsole()
        {
            console.gameObject.SetActive(!console.gameObject.activeSelf);
        }

        public void ToggleConsole(bool enable)
        {
            console.gameObject.SetActive(enable);
        }

        private void ConsoleLog(string condition, string trace, LogType type)
        {
            ToggleConsole(true);

            var color = type switch
            {
                LogType.Error => "#ff1700",
                LogType.Warning => "#ff8e00",
                LogType.Exception => "#f05454",
                LogType.Assert => "white",
                LogType.Log => "white",
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };

            _logLines.Add(
                $"<color=#b8b8b8>[{DateTime.Now:h:mm:ss}]</color><color={color}>[{type.ToString()}] {condition}</color>");

            if (_logLines.Count > 30)
            {
                _logLines.RemoveAt(0);
            }

            _logUpdated = true;
        }
    }
}