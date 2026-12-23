using System.IO;
//using static Android.Icu.Text.IDNA;

namespace MovieApp_android
{
    public static class Constants
    {
        public static Microsoft.Maui.Controls.Label label_base = new Microsoft.Maui.Controls.Label { Text = "История пуста" };
        public static string[,] movies = { { "Премьера", "Повтор", "Документальный", "Детский", "Ночной показ" }, { "12000", "7000", "4000", "5000", "8000" } };
        public static string lastResult = "text";
        public static string path = System.IO.Path.Combine(AppContext.BaseDirectory, "history.txt");
        public static string Megapath = System.IO.Path.Combine(AppContext.BaseDirectory, "log.txt");
        public static string[] lines = new FileInfo(path).Exists ? File.ReadAllLines(path) : Array.Empty<string>();
    }
}