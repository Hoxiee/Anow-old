using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Plugins.CommandTerminal
{
    public enum TerminalState
    {
        Close,
        OpenSmall,
        OpenFull
    }

    public class Terminal : MonoBehaviour
    {
        [Header("Window")]
        [Range(0, 1)]
        [SerializeField]
        private float MaxHeight = 0.7f;

        [SerializeField]
        [Range(0, 1)]
        private float SmallTerminalRatio = 0.33f;

        [Range(100, 1000)]
        [SerializeField]
        private float ToggleSpeed = 360;

        [SerializeField] private int BufferSize = 512;
        
        [Header("Input")]
        [SerializeField] private Font ConsoleFont;
        [SerializeField] private string InputCaret = ">";
        [SerializeField] private bool ShowGUIButtons;
        [SerializeField] private bool RightAlignButtons;

        [Header("Theme")]
        [Range(0, 1)]
        [SerializeField] private float InputContrast;
        [Range(0, 1)]
        [SerializeField] private float InputAlpha = 0.5f;

        [SerializeField] private Color BackgroundColor = Color.black;
        [SerializeField] private Color ForegroundColor = Color.white;
        [SerializeField] private Color ShellColor = Color.white;
        [SerializeField] private Color InputColor = Color.cyan;
        [SerializeField] private Color WarningColor = Color.yellow;
        [SerializeField] private Color ErrorColor = Color.red;

        private TerminalState _state;
        private TextEditor _editorState;
        private bool _inputFix;
        private bool _moveCursor;
        private bool _initialOpen;
        private Rect _window;
        private float _currentOpenT;
        private float _openTarget;
        private float _realWindowSize;
        private string _commandText;
        private string _cachedCommandText;
        private Vector2 _scrollPosition;
        private GUIStyle _windowStyle;
        private GUIStyle _labelStyle;
        private GUIStyle _inputStyle;
        private Texture2D _backgroundTexture;
        private Texture2D _inputBackgroundTexture;
        private readonly InputAction _toggleConsoleSmallInput = new InputAction();
        private readonly InputAction _toggleConsoleFullInput = new InputAction();

        public static CommandLog Buffer { get; private set; }
        public static CommandShell Shell { get; private set; }
        public static CommandHistory History { get; private set; }
        public static CommandAutocomplete Autocomplete { get; private set; }

        public static bool IssuedError => Shell.IssuedErrorMessage != null;

        public bool IsClosed => _state == TerminalState.Close && Mathf.Approximately(_currentOpenT, _openTarget);

        public static void Log(string format, params object[] message)
        {
            Log(TerminalLogType.ShellMessage, format, message);
        }

        public static void Log(TerminalLogType type, string format, params object[] message)
        {
            Buffer.HandleLog(string.Format(format, message), type);
        }

        public void SetState(TerminalState newState)
        {
            _inputFix = true;
            _cachedCommandText = _commandText;
            _commandText = "";

            switch (newState)
            {
                case TerminalState.Close:
                {
                    _openTarget = 0;
                    break;
                }
                case TerminalState.OpenSmall:
                {
                    _openTarget = Screen.height * MaxHeight * SmallTerminalRatio;
                    if (_currentOpenT > _openTarget)
                    {
                        _openTarget = 0;
                        _state = TerminalState.Close;
                        return;
                    }

                    _realWindowSize = _openTarget;
                    _scrollPosition.y = int.MaxValue;
                    break;
                }
                default:
                {
                    _realWindowSize = Screen.height * MaxHeight;
                    _openTarget = _realWindowSize;
                    break;
                }
            }

            _state = newState;
        }

        public void ToggleToSmall()
        {
            ToggleState(TerminalState.OpenSmall);
        }
        
        public void ToggleToFull()
        {
            ToggleState(TerminalState.OpenFull);
        }

        private void ToggleState(TerminalState newState)
        {
            SetState(_state == newState ? TerminalState.Close : newState);
        }

        private void OnEnable()
        {
            Buffer = new CommandLog(BufferSize);
            Shell = new CommandShell();
            History = new CommandHistory();
            Autocomplete = new CommandAutocomplete();

            Application.logMessageReceived += HandleUnityLog;
        }

        private void OnDisable()
        {
            Application.logMessageReceived -= HandleUnityLog;
        }

        private void Awake()
        {
            _toggleConsoleSmallInput.AddBinding("<Keyboard>/backquote", "Tap");
            _toggleConsoleSmallInput.AddBinding("<XInputController>/select", "MultiTap(tapCount=2)");
            _toggleConsoleSmallInput.Enable();
            
            _toggleConsoleFullInput.AddBinding("<Keyboard>/backquote", "SlowTap");
            _toggleConsoleFullInput.Enable();

            _toggleConsoleSmallInput.performed += delegate
            {
                ToggleState(TerminalState.OpenSmall);
                _initialOpen = true;
            };
            _toggleConsoleFullInput.performed += delegate
            {
                ToggleState(TerminalState.OpenFull);
                _initialOpen = true;
            };
        }

        private void Start()
        {
            if (ConsoleFont == null)
            {
                ConsoleFont = Font.CreateDynamicFontFromOSFont("Courier New", 16);
                Debug.LogWarning("Command Console Warning: Please assign a font.");
            }

            _commandText = "";
            _cachedCommandText = _commandText;

            SetupWindow();
            SetupInput();
            SetupLabels();

            Shell.RegisterCommands();

            if (IssuedError)
            {
                Log(TerminalLogType.Error, "Error: {0}", Shell.IssuedErrorMessage);
            }

            foreach (var command in Shell.Commands)
            {
                Autocomplete.Register(command.Key);
            }
        }

        private void OnGUI()
        {
            if (ShowGUIButtons)
            {
                DrawGUIButtons();
            }

            if (IsClosed)
            {
                return;
            }

            HandleOpenness();
            _window = GUILayout.Window(88, _window, DrawConsole, "", _windowStyle);
        }

        private void SetupWindow()
        {
            _realWindowSize = Screen.height * MaxHeight / 3;
            _window = new Rect(0, _currentOpenT - _realWindowSize, Screen.width, _realWindowSize);

            _backgroundTexture = new Texture2D(1, 1);
            _backgroundTexture.SetPixel(0, 0, BackgroundColor);
            _backgroundTexture.Apply();

            _windowStyle = new GUIStyle
            {
                normal = {background = _backgroundTexture}, padding = new RectOffset(4, 4, 4, 4)
            };
            _windowStyle.normal.textColor = ForegroundColor;
            _windowStyle.font = ConsoleFont;
        }

        private void SetupLabels()
        {
            _labelStyle = new GUIStyle
            {
                font = ConsoleFont, 
                normal =
                {
                    textColor = ForegroundColor
                },
                wordWrap = true
            };
        }

        private void SetupInput() {
            _inputStyle = new GUIStyle
            {
                padding = new RectOffset(4, 4, 4, 4),
                font = ConsoleFont,
                fixedHeight = ConsoleFont.fontSize * 1.4f,
                normal = {textColor = InputColor}
            };

            var darkBackground = new Color
            {
                r = BackgroundColor.r - InputContrast,
                g = BackgroundColor.g - InputContrast,
                b = BackgroundColor.b - InputContrast,
                a = InputAlpha
            };

            _inputBackgroundTexture = new Texture2D(1, 1);
            _inputBackgroundTexture.SetPixel(0, 0, darkBackground);
            _inputBackgroundTexture.Apply();
            _inputStyle.normal.background = _inputBackgroundTexture;
        }

        private void DrawConsole(int window2D)
        {
            GUILayout.BeginVertical();

            _scrollPosition = GUILayout.BeginScrollView(
                _scrollPosition,
                false,
                false,
                GUIStyle.none,
                GUIStyle.none);
            GUILayout.FlexibleSpace();
            DrawLogs();
            GUILayout.EndScrollView();

            if (_moveCursor)
            {
                CursorToEnd();
                _moveCursor = false;
            }

            if (Event.current.Equals(Event.KeyboardEvent("escape")))
            {
                SetState(TerminalState.Close);
            }
            else if (Event.current.Equals(Event.KeyboardEvent("return")))
            {
                EnterCommand();
            }
            else if (Event.current.Equals(Event.KeyboardEvent("up")))
            {
                _commandText = History.Previous();
                _moveCursor = true;
            }
            else if (Event.current.Equals(Event.KeyboardEvent("down")))
            {
                _commandText = History.Next();
            }
            else if (Event.current.Equals(Event.KeyboardEvent("leftalt")))
            {
                CompleteCommand();
                _moveCursor = true;
            }

            GUILayout.BeginHorizontal();

            if (InputCaret != "")
            {
                GUILayout.Label(InputCaret, _inputStyle, GUILayout.Width(ConsoleFont.fontSize));
            }

            GUI.SetNextControlName("command_text_field");
            _commandText = GUILayout.TextField(_commandText, _inputStyle);

            if (_inputFix && _commandText.Length > 0)
            {
                _commandText = _cachedCommandText;
                _inputFix = false;
            }

            if (_initialOpen)
            {
                GUI.FocusControl("command_text_field");
                _initialOpen = false;
            }

            if (ShowGUIButtons && GUILayout.Button("| run", _inputStyle, GUILayout.Width(Screen.width / 10f)))
            {
                EnterCommand();
            }

            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
        }

        private void DrawLogs()
        {
            foreach (var log in Buffer.Logs)
            {
                _labelStyle.normal.textColor = GetLogColor(log.Type);
                GUILayout.Label(log.Message, _labelStyle);
            }
        }

        private void DrawGUIButtons()
        {
            var size = ConsoleFont.fontSize;
            float xPosition = RightAlignButtons ? Screen.width - 7 * size : 0;

            GUILayout.BeginArea(new Rect(xPosition, _currentOpenT, 7 * size, size * 2));
            GUILayout.BeginHorizontal();

            if (GUILayout.Button("Small", _windowStyle))
            {
                ToggleState(TerminalState.OpenSmall);
            }
            else if (GUILayout.Button("Full", _windowStyle))
            {
                ToggleState(TerminalState.OpenFull);
            }

            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private void HandleOpenness()
        {
            var dt = ToggleSpeed * Time.deltaTime;

            if (_currentOpenT < _openTarget)
            {
                _currentOpenT += dt;
                if (_currentOpenT > _openTarget) _currentOpenT = _openTarget;
            }
            else if (_currentOpenT > _openTarget)
            {
                _currentOpenT -= dt;
                if (_currentOpenT < _openTarget) _currentOpenT = _openTarget;
            }
            else
            {
                if (_inputFix)
                {
                    _inputFix = false;
                }

                return;
            }

            _window = new Rect(0, _currentOpenT - _realWindowSize, Screen.width, _realWindowSize);
        }

        private void EnterCommand()
        {
            Log(TerminalLogType.Input, "{0}", _commandText);
            Shell.RunCommand(_commandText);
            History.Push(_commandText);

            if (IssuedError)
            {
                Log(TerminalLogType.Error, "Error: {0}", Shell.IssuedErrorMessage);
            }

            _commandText = "";
            _scrollPosition.y = int.MaxValue;
        }

        private void CompleteCommand()
        {
            var headText = _commandText;
            var formatWidth = 0;

            var completionBuffer = Autocomplete.Complete(ref headText, ref formatWidth);
            var completionLength = completionBuffer.Length;

            if (completionLength != 0)
            {
                _commandText = headText;
            }

            if (completionLength > 1)
            {
                var logBuffer = new StringBuilder();

                foreach (var completion in completionBuffer)
                {
                    logBuffer.Append(completion.PadRight(formatWidth + 4));
                }

                Log("{0}", logBuffer);
                _scrollPosition.y = int.MaxValue;
            }
        }

        private void CursorToEnd()
        {
            _editorState ??= (TextEditor) GUIUtility.GetStateObject(typeof(TextEditor), GUIUtility.keyboardControl);

            _editorState.MoveCursorToPosition(new Vector2(999, 999));
        }

        private void HandleUnityLog(string message, string stackTrace, LogType type)
        {
            Buffer.HandleLog(message, stackTrace, (TerminalLogType) type);
            _scrollPosition.y = int.MaxValue;
        }

        private Color GetLogColor(TerminalLogType type)
        {
            return type switch
            {
                TerminalLogType.Message => ForegroundColor,
                TerminalLogType.Warning => WarningColor,
                TerminalLogType.Input => InputColor,
                TerminalLogType.ShellMessage => ShellColor,
                _ => ErrorColor
            };
        }
    }
}
