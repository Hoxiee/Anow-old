using System.Collections.Generic;
using CC.Console;
using Game.Scripts.Core.MenuManagement;
using UnityEngine;

namespace Game.Scripts._DEBUG_
{
    public static class DebugConsoleCommands
    {
        [RegisterCommand("Test.Dialog", Help = "Test dialog instance")]
        private static void TestDialog(string[] args)
        {
            var dialog = new Dialog.DialogData
            {
                Header = "Test Dialog",
                Message = "Dialog for debugging the dialog system",
                Buttons = new List<Dialog.DialogData.DialogButton>
                {
                    new()
                    {
                        Text = "CANCEL",
                        Color = new Color(0.99607f, 0.77647f, 0.73725f, 1),
                        Callback = () =>
                        {
                            Debug.Log("<color=red>Cancel</color>");
                            MenuManager.Instance.CloseDialog();
                        }
                    },
                    new()
                    {
                        Text = "SUBMIT",
                        Color = new Color(0.85882f, 0.99607f, 0.73725f, 1),
                        Callback = () =>
                        {
                            Debug.Log("<color=lime>Submit</color>");
                            MenuManager.Instance.ShowDialog(new Dialog.DialogData
                            {
                                Header = "Test Dialog Info",
                                Message = "This dialog can be closed",
                                Buttons = new List<Dialog.DialogData.DialogButton>
                                {
                                    new()
                                    {
                                        Text = "CLOSE",
                                        Color = new Color(0.93725f, 0.75686f, 0.75686f, 1),
                                        Callback = () =>
                                        {
                                            Debug.Log("<color=red>Close</color>");
                                            MenuManager.Instance.CloseDialog();
                                        }
                                    }
                                }
                            });
                        }
                    }
                }
            };

            MenuManager.Instance.ShowDialog(dialog);
        }
    }
}