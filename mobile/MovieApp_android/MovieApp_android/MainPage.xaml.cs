using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using ZXing.Net.Maui;

namespace MovieApp_android
{
    public partial class MainPage : ContentPage
    {
        private readonly Program _program;

        // ===== приём истории с ПК =====
        private int _expectedCount = -1;
        private readonly Dictionary<int, string> _chunks = new();
        private bool _isReceiving;
        private bool _isProcessingFrame;

        public MainPage()
        {
            InitializeComponent();
            _program = new Program(this);
            text_sot.Text = Environment.UserName;
            Program.readFile();

            cameraView.Options = new BarcodeReaderOptions
            {
                Formats = BarcodeFormats.TwoDimensional,
                AutoRotate = true,
                Multiple = false,
                TryHarder = true
            };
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
            Constants.lines = Array.Empty<string>();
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
                label_container.Children.Add(label_clear);
                File.AppendAllText(Constants.path, $"{label_clear.Text}\n");
                Program.MegaLog($"{label_clear.Text}", Constants.lastResult == "Ввод не принят" ? true : false);
            }
            catch (Exception ex)
            {
                Program.MegaLog(ex.ToString(), true);
            }
        }

        // ===================== Сканирование с ПК =====================

        private async void OnAcceptFromPcClicked(object? sender, EventArgs e)
        {
            var status = await Permissions.RequestAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
            {
                await DisplayAlert("Нет доступа", "Нужно разрешение на камеру", "OK");
                return;
            }

            ResetReceiveState();
            cameraContainer.IsVisible = true;
            cameraView.IsDetecting = true;
            statusLabel.Text = "Наведите на QR «Начало»";
        }

        private async void OnCloseCameraClicked(object? sender, EventArgs e)
        {
            // Закрывать можно только если ещё не начали ИЛИ уже всё принято
            if (_isReceiving && _expectedCount > 0 && _chunks.Count < _expectedCount)
            {
                await DisplayAlert(
                    "Нельзя закрыть",
                    $"Принято {_chunks.Count} из {_expectedCount}. Досканируйте все куски.",
                    "OK");
                return;
            }

            CloseCamera();
        }

        private void CloseCamera()
        {
            cameraView.IsDetecting = false;
            cameraContainer.IsVisible = false;
            if (!_isReceiving)
                statusLabel.Text = "";
        }

        private void OnBarcodesDetected(object? sender, BarcodeDetectionEventArgs e)
        {
            if (_isProcessingFrame) return;

            var raw = e.Results?.FirstOrDefault()?.Value;
            if (string.IsNullOrWhiteSpace(raw)) return;

            _isProcessingFrame = true;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                try
                {
                    ProcessQr(raw.Trim());
                }
                finally
                {
                    _isProcessingFrame = false;
                }
            });
        }

        private void ProcessQr(string value)
        {
            // 1) QR «Начало» — чистое число N (кол-во строк)
            if (!_isReceiving && int.TryParse(value, out int n) && n >= 0)
            {
                _expectedCount = n;
                _chunks.Clear();
                _isReceiving = true;

                if (n == 0)
                {
                    statusLabel.Text = "История пуста (0 строк)";
                    Program.ApplyHistory(Array.Empty<string>());
                    _isReceiving = false;
                    CloseCamera();
                    statusLabel.Text = "Принята пустая история с ПК";
                }
                else
                {
                    statusLabel.Text = "Ждём кусок";
                }
                return;
            }

            // 2) кусок: "строка;индекс"
            if (!_isReceiving) return;

            int sep = value.LastIndexOf(';');
            if (sep <= 0 || sep == value.Length - 1) return;

            string line = value[..sep];
            if (!int.TryParse(value[(sep + 1)..], out int index)) return;
            if (index < 0 || index >= _expectedCount) return;

            _chunks[index] = line;

            int received = _chunks.Count;
            statusLabel.Text = received < _expectedCount
                ? $"Ждём кусок ({received}/{_expectedCount})"
                : "Все куски получены";

            if (received == _expectedCount)
            {
                var ordered = new string[_expectedCount];
                for (int i = 0; i < _expectedCount; i++)
                    ordered[i] = _chunks.TryGetValue(i, out var s) ? s : "";

                Program.ApplyHistory(ordered);
                _isReceiving = false;
                CloseCamera();
                statusLabel.Text = $"Принято {_expectedCount} строк с ПК";
            }
        }

        private void ResetReceiveState()
        {
            _expectedCount = -1;
            _chunks.Clear();
            _isReceiving = false;
            _isProcessingFrame = false;
        }
    }
}
