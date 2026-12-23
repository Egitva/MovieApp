using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using System.Windows;
using System.IO;

namespace MovieApp_android
{
    public partial class MainPage : ContentPage
    {
        private readonly Program _program;
        public MainPage()
        {
            InitializeComponent();
            _program = new Program(this);
            text_sot.Text = Environment.UserName;
            Program.readFile();
        }

        public void UpdateLabelText(string newText)
        {
            label1.Text = newText;
        }

        public string showResult(int i)
        {
            try
            {
                return ("Начисление проката: " + (int.Parse(Constants.movies[1, i]) * int.Parse(textbox2.Text)).ToString());
            }
            catch
            {
                return "Ввод не принят";
            }
        }

        private void Button_Click(object? sender, EventArgs e)
        {
            Program.Counter(textbox1.Text);
            downLog();
        }

        private void clear_Click(object? sender, EventArgs e)
        {
            label_container.Children.Clear();
            Constants.label_base.Text = "История пуста";
            label_container.Children.Add(Constants.label_base);
            File.WriteAllText(Constants.path, String.Empty);
            Program.MegaLog("Cleared history", false);
        }

        public void downLog()
        {
            try
            {
                if (Constants.label_base.Text == "История пуста")
                {
                    label_container.Children.Clear();
                    Constants.label_base.Text = String.Empty;
                }
                Microsoft.Maui.Controls.Label label_clear = new Microsoft.Maui.Controls.Label { };
                if (text_sot.Text == string.Empty)
                {
                    label_clear.Text = (DateTime.Now.ToString("HH:mm:ss") + ", " + textbox1.Text + ", " + textbox2.Text + " — " + Constants.lastResult);
                }
                else
                {
                    label_clear.Text = (DateTime.Now.ToString("HH:mm:ss") + ", " + text_sot.Text + ", " + textbox1.Text + ", " + textbox2.Text + " — " + Constants.lastResult);
                }
                //label_container.Height += 27;
                label_container.Children.Add(label_clear);
                File.AppendAllText(Constants.path, $"{label_clear.Text}\n");
                Program.MegaLog($"{label_clear.Text}", Constants.lastResult == "Ввод не принят" ? true : false);
            }
            catch (Exception ex)
            {
                Program.MegaLog(ex.ToString(), true);
            }
        }

    }
}
