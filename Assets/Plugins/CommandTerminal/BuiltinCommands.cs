using System.Diagnostics;
using System.Text;

namespace Plugins.CommandTerminal
{
    public static class BuiltinCommands
    {
        [RegisterCommand(Help = "Clear the command console", MaxArgCount = 0)]
        private static void CommandClear(CommandArg[] args)
        {
            Terminal.Buffer.Clear();
        }

        [RegisterCommand(Help = "Display help information about a command", MaxArgCount = 1)]
        private static void CommandHelp(CommandArg[] args)
        {
            if (args.Length == 0)
            {
                foreach (var command in Terminal.Shell.Commands)
                {
                    Terminal.Log("{0}: {1}", command.Key.PadRight(16), command.Value.Help);
                }

                return;
            }

            var commandName = args[0].String.ToUpper();

            if (!Terminal.Shell.Commands.ContainsKey(commandName))
            {
                Terminal.Shell.IssueErrorMessage("Command {0} could not be found.", commandName);
                return;
            }

            var info = Terminal.Shell.Commands[commandName];

            if (info.Help == null)
            {
                Terminal.Log("{0} does not provide any help documentation.", commandName);
            }
            else if (info.Hint == null)
            {
                Terminal.Log(info.Help);
            }
            else
            {
                Terminal.Log("{0}\nUsage: {1}", info.Help, info.Hint);
            }
        }

        [RegisterCommand(Help = "Time the execution of a command", MinArgCount = 1)]
        private static void CommandTime(CommandArg[] args)
        {
            var sw = new Stopwatch();
            sw.Start();

            Terminal.Shell.RunCommand(JoinArguments(args));

            sw.Stop();
            Terminal.Log("Time: {0}ms", (double) sw.ElapsedTicks / 10000);
        }

        [RegisterCommand(Help = "Output message")]
        private static void CommandPrint(CommandArg[] args)
        {
            Terminal.Log(JoinArguments(args));
        }

#if DEBUG
        [RegisterCommand(Help = "Output the stack trace of the previous message", MaxArgCount = 0)]
        private static void CommandTrace(CommandArg[] args)
        {
            var logCount = Terminal.Buffer.Logs.Count;

            if (logCount - 2 < 0)
            {
                Terminal.Log("Nothing to trace.");
                return;
            }

            var logItem = Terminal.Buffer.Logs[logCount - 2];

            if (logItem.StackTrace == "")
            {
                Terminal.Log("{0} (no trace)", logItem.Message);
            }
            else
            {
                Terminal.Log(logItem.StackTrace);
            }
        }
#endif

        [RegisterCommand(Help = "List all variables or set a variable value")]
        private static void CommandSet(CommandArg[] args)
        {
            if (args.Length == 0)
            {
                foreach (var kv in Terminal.Shell.Variables)
                {
                    Terminal.Log("{0}: {1}", kv.Key.PadRight(16), kv.Value);
                }

                return;
            }

            var variableName = args[0].String;

            if (variableName[0] == '$')
            {
                Terminal.Log(TerminalLogType.Warning, "Warning: Variable name starts with '$', '${0}'.", variableName);
            }

            Terminal.Shell.SetVariable(variableName, JoinArguments(args, 1));
        }

        [RegisterCommand(Help = "No operation")]
        private static void CommandNoop(CommandArg[] args)
        {
        }

        [RegisterCommand(Help = "Quit running application", MaxArgCount = 0)]
        private static void CommandQuit(CommandArg[] args)
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private static string JoinArguments(CommandArg[] args, int start = 0)
        {
            var sb = new StringBuilder();
            var argLength = args.Length;

            for (var i = start; i < argLength; i++)
            {
                sb.Append(args[i].String);

                if (i < argLength - 1)
                {
                    sb.Append(" ");
                }
            }

            return sb.ToString();
        }
    }
}
