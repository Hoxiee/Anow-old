using System.Collections.Generic;
using CC.Console;
using Game.Scripts.Core.MenuManagement;
using UnityEngine;

namespace Game.Scripts._DEBUG_
{
    public static class DebugConsoleCommands
    {
        private static class DebugCommands
        {
            [RegisterCommand("Menu.Show", Help = "Open menu with MenuManager")]
            private static void MenuShow(string[] args)
            {
                if (args.Length != 1)
                {
                    Console.LogError($"[DEBUG] Menu.Show must have 1 argument");
                    return;
                }

                if (MenuManager.Instance.Show(args[0]) == false)
                {
                    Console.LogError($"[DEBUG] MenuManager not contain menu \"{args[0]}\"");
                }
            }

            [RegisterCommand("Menu.Close", Help = "Close current menu")]
            private static void MenuClose(string[] args)
            {
                if (MenuManager.Instance.CurrentMenu != null)
                {
                    MenuManager.Instance.CurrentMenu.Hide();
                }
            }

            [RegisterCommand("Menu.Last", Help = "Show last opened menu")]
            private static void MenuLast(string[] args)
            {
                MenuManager.Instance.ShowLast();
            }
        }

        private static class TestCommands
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
}