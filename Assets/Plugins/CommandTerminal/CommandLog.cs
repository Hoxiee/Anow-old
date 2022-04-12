using System.Collections.Generic;
using UnityEngine;

namespace Plugins.CommandTerminal
{
    public enum TerminalLogType
    {
        Error = LogType.Error,
        Assert = LogType.Assert,
        Warning = LogType.Warning,
        Message = LogType.Log,
        Exception = LogType.Exception,
        Input,
        ShellMessage
    }

    public struct LogItem
    {
        public TerminalLogType Type;
        public string Message;
        public string StackTrace;
    }

    public class CommandLog
    {
        private readonly int _maxItems;

        public List<LogItem> Logs { get; } = new List<LogItem>();

        public CommandLog(int maxItems)
        {
            _maxItems = maxItems;
        }

        public void HandleLog(string message, TerminalLogType type)
        {
            HandleLog(message, "", type);
        }

        public void HandleLog(string message, string stackTrace, TerminalLogType type)
        {
            var log = new LogItem
            {
                Message = message,
                StackTrace = stackTrace,
                Type = type
            };

            Logs.Add(log);

            if (Logs.Count > _maxItems)
            {
                Logs.RemoveAt(0);
            }
        }

        public void Clear()
        {
            Logs.Clear();
        }
    }
}
