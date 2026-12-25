using System.IO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MovieApp_android
{
    public class Program
    {
        public static MainPage? _window;
        public Program(MainPage window)
        {
            _window = window;
        }

        public static void Counter(string line)
        {
            try
            {
                for (int i = 0; i < Constants.movies.GetLength(1); i++)
                {
                    if (String.Equals(Constants.movies[0, i], line) && (_window != null))
                    {
                        Constants.lastResult = _window.showResult(i);
                        _window.UpdateLabelText(Constants.lastResult);
                        break;
                    }
                }
            }
            catch
            {
                Constants.lastResult = "Ввод не принят";
                if (_window != null)
                    _window.UpdateLabelText(Constants.lastResult);
            }
        }

        public static void readFile()
        {
            try
            {
                var info = new FileInfo(Constants.path);
                bool isEmpty = !info.Exists || info.Length == 0;
                if (_window != null)
                {
                    if (isEmpty)
                    {
                        _window.label_container.Children.Add(Constants.label_base);
                    }
                    else
                    {
                        for (int i = 0; i < Constants.lines.Length; i++)
                        {
                            _window.label_container.Children.Add(new Microsoft.Maui.Controls.Label { Text = Constants.lines[i] });
                        }
                        Constants.label_base.Text = String.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                Program.MegaLog(ex.ToString(), true);
            }
        }

        /// <summary>
        /// Заменяет историю на телефоне данными, принятыми с ПК через QR.
        /// </summary>
        public static void ApplyHistory(string[] lines)
        {
            try
            {
                File.WriteAllLines(Constants.path, lines);
                Constants.lines = lines;

                if (_window == null) return;

                _window.label_container.Children.Clear();
                if (lines.Length == 0)
                {
                    Constants.label_base.Text = "История пуста";
                    _window.label_container.Children.Add(Constants.label_base);
                }
                else
                {
                    Constants.label_base.Text = String.Empty;
                    foreach (var line in lines)
                    {
                        _window.label_container.Children.Add(new Microsoft.Maui.Controls.Label { Text = line });
                    }
                }

                MegaLog($"History replaced from PC, {lines.Length} lines", false);
            }
            catch (Exception ex)
            {
                MegaLog(ex.ToString(), true);
            }
        }

        public static void MegaLog(string log, bool err)
        {
            if (err)
            {
                File.AppendAllText(Constants.Megapath, $"[ERROR] {log}\n");
            }
            else
            {
                File.AppendAllText(Constants.Megapath, $"[INFO] {log}\n");
            }
        }
    }
}
