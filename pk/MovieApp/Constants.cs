using QRCoder.Xaml;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows.Media;
using System.Windows.Threading;

namespace MovieApp
{
    public static class Constants
    {
        public static System.Windows.Controls.Label label_base = new System.Windows.Controls.Label { Content = "История пуста" };
        public static string[,] movies = { { "Премьера", "Повтор", "Документальный", "Детский", "Ночной показ" }, { "12000", "7000", "4000", "5000", "8000" } };
        public static string lastResult = "text";
        public static string path = System.IO.Path.Combine(AppContext.BaseDirectory, "history.txt");
        public static string Megapath = System.IO.Path.Combine(AppContext.BaseDirectory, "log.txt");
        public static string[] lines()
        {
            return File.ReadAllLines(path);
        }
        public static List<DrawingImage> QRcodes = new();
        /*
        public static List<DrawingImage> AddCode(XamlQRCode qrCode) 
        {
            QRcodes.Add(qrCode.GetGraphic(20));
            return new List<DrawingImage>();
        }
        */
        public static int curcode;
        public static JsonSerializerOptions options = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            WriteIndented = true
        };
        public static DispatcherTimer? _timer;
    }
}