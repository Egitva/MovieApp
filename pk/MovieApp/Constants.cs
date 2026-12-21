using System.IO;

namespace MovieApp
{
    public static class Constants
    {
        public static System.Windows.Controls.Label label_base = new System.Windows.Controls.Label { Content = "История пуста" };
        public static string[,] movies = { { "Премьера", "Повтор", "Документальный", "Детский", "Ночной показ" }, { "12000", "7000", "4000", "5000", "8000" } };
        public static string lastResult = "text";
        public static string path = System.IO.Path.Combine(AppContext.BaseDirectory, "history.txt");
        public static string Megapath = System.IO.Path.Combine(AppContext.BaseDirectory, "log.txt");
        public static string[] lines = File.ReadAllLines(path);
    }
}