using System.IO;
using System.Windows.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using System.Windows;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MovieApp
{
    public class Program
    {
        public static MainWindow? _window;
        public Program(MainWindow window)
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
                        _window.label1.Content = Constants.lastResult;
                        break;
                    }
                }
            }
            catch
            {
                Constants.lastResult = "Ввод не принят";
                if (_window != null)
                    _window.label1.Content = Constants.lastResult;
            }
        }

        public static void ForCode()
        {
            if ((_window != null) && (Constants.QRcodes != null) && (Constants.curcode < Constants.lines().Length))
            {
                Constants.curcode += 1;
                _window.QRImage.Source = Constants.QRcodes[Constants.curcode-1];
                _window.labelQR.Content = $"{Constants.curcode} из {Constants.lines().Length}";
            }
        }

        public static void BaCode()
        {
            if ((_window != null) && (Constants.QRcodes != null) && (Constants.curcode > 1))
            {
                Constants.curcode -= 1;
                _window.QRImage.Source = Constants.QRcodes[Constants.curcode];
                _window.labelQR.Content = $"{Constants.curcode} из {Constants.lines().Length}";
            }
        }

        public static void readFile()
        {
            try
            {
                if (_window != null)
                {
                    var info = new FileInfo(Constants.path);
                    bool isEmpty = !info.Exists || info.Length == 0;
                    if (isEmpty)
                    {
                        _window.label_container.Children.Add(Constants.label_base);
                    }
                    else
                    {
                        for (int i = 0; i < Constants.lines().Length; i++)
                        {
                            _window.label_container.Height += 27;
                            _window.label_container.Children.Add(new System.Windows.Controls.Label { Content = Constants.lines()[i] });
                        }
                        Constants.label_base.Content = String.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                Program.MegaLog(ex.ToString(), true);
            }
        }

        public static void Visib()
        {
            if (_window != null)
            {
                if ((_window.labelQR.Visibility != Visibility.Visible))
                {
                    _window.labelQR.Visibility = Visibility.Visible;
                    _window.btn_back.Visibility = Visibility.Visible;
                    _window.btn_forward.Visibility = Visibility.Visible;
                    _window.QRImage.Visibility = Visibility.Visible;
                }
                else
                {
                    _window.labelQR.Visibility = Visibility.Hidden;
                    _window.btn_back.Visibility = Visibility.Hidden;
                    _window.btn_forward.Visibility = Visibility.Hidden;
                    _window.QRImage.Visibility = Visibility.Hidden;
                }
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