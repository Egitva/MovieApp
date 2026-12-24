using MovieApp;
using QRCoder;
using QRCoder.Xaml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Emit;
using System.Text;
using System.Text.Json;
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
using System.Text.Encodings.Web;
using System.Text.Unicode;
//using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MovieApp
{
    public partial class MainWindow : Window
    {
        private readonly Program _program;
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
            Constants.QRcodes = new();
            label_container.Children.Add(Constants.label_base);
            File.WriteAllText(Constants.path, String.Empty);
            if (labelQR.Visibility == Visibility.Visible)
                Program.Visib();
            Program.MegaLog("Cleared history", false);
        }

        public void downLog()
        {
            try
            {
                if (Constants.label_base.Content.ToString() == "История пуста")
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

        public void QRGen()
        {
            for (int i = 0; i < Constants.lines().Length; i++)
            {
                //string jsonPayload = JsonSerializer.Serialize(File.ReadAllLines(Constants.path), Constants.options);
                if (string.IsNullOrWhiteSpace(Constants.lines()[i])) return;

                using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(Constants.lines()[i], QRCodeGenerator.ECCLevel.Q))
                {
                    XamlQRCode qrCode = new XamlQRCode(qrCodeData);
                    //DrawingImage qrCodeAsXaml = qrCode.GetGraphic(20);
                    Constants.AddCode(qrCode);

                    //QRImage.Source = qrCodeAsXaml;
                }
            }
            if ((Constants.QRcodes != null) && (Constants.label_base.Content.ToString() != "История пуста"))
            {
                QRImage.Source = Constants.QRcodes[0];
                labelQR.Content = $"{Constants.curcode + 1} из {Constants.lines().Length}";
                if (labelQR.Visibility != Visibility.Visible)
                    Program.Visib();
            }
        }
        
        private void generate_button_Click(object sender, RoutedEventArgs e)
        {
            QRGen();
        }

        private void btn_forward_Click(object sender, RoutedEventArgs e)
        {
            Program.ForCode();
        }

        private void btn_back_Click(object sender, RoutedEventArgs e)
        {
            Program.BaCode();
        }
    }
}
