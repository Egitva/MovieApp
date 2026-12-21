using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using MovieApp;

namespace MovieApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static Program _program;
        public MainWindow()
        {
            InitializeComponent();
            _program = new Program(this);
            text_sot.Text = Environment.UserName;
            Program.readFile();
        }

        public string showResult(int i)
        {
            try{
                return ("Начисление проката: " + (int.Parse(Constants.movies[1, i]) * int.Parse(textbox2.Text)).ToString());
            }
            catch
            {
                return "Ввод не принят";
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Program.Counter(textbox1.Text);
            downLog();
        }

        private void clear_Click(object sender, RoutedEventArgs e)
        {
            label_container.Children.Clear();
            Constants.label_base.Content = "История пуста";
            label_container.Children.Add(Constants.label_base);
            File.WriteAllText(Constants.path, String.Empty);
            Program.MegaLog("Cleared history", false);
        }

        public void downLog()
        {
            try
            {
                if (Constants.label_base.Content == "История пуста")
                {
                    label_container.Children.Clear();
                    Constants.label_base.Content = String.Empty;
                }
                System.Windows.Controls.Label label_clear = new System.Windows.Controls.Label { };
                if (text_sot.Text == string.Empty)
                {
                    label_clear.Content = (DateTime.Now.ToString("HH:mm:ss") + ", " + textbox1.Text + ", " + textbox2.Text + " — " + Constants.lastResult);
                }
                else
                {
                    label_clear.Content = (DateTime.Now.ToString("HH:mm:ss") + ", " + text_sot.Text + ", " + textbox1.Text + ", " + textbox2.Text + " — " + Constants.lastResult);
                }
                label_container.Height += 27;
                label_container.Children.Add(label_clear);
                File.AppendAllText(Constants.path, $"{label_clear.Content}\n");
                Program.MegaLog($"{label_clear.Content}", Constants.lastResult == "Ввод не принят" ? true : false);
            }
            catch (Exception ex)
            {
                Program.MegaLog(ex.ToString(), true);
            }
        }
    }
}
