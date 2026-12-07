using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using Avionics.Core;

namespace Avionics.App
{
    public partial class MainWindow : Window
    {
        private readonly SensorEmulator _sensor = new SensorEmulator();
        private readonly DispatcherTimer _timer;
        private bool _isRunning = false;

        public MainWindow()
        {
            InitializeComponent();
            
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
        }

        private void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            if (!_isRunning)
            {
                _timer.Start();
                _isRunning = true;
                BtnStart.Content = "Остановить мониторинг";
                AddLog("Система мониторинга запущена.");
            }
            else
            {
                _timer.Stop();
                _isRunning = false;
                BtnStart.Content = "Запустить мониторинг";
                AddLog("Система мониторинга остановлена.");
            }
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            TelemetryData data = _sensor.GetNextReading();
            
            PbAltitude.Value = data.Altitude;
            TxtAltitude.Text = data.Altitude.ToString("F0");

            PbSpeed.Value = data.Speed;
            TxtSpeed.Text = data.Speed.ToString("F0");

            PbTemp.Value = data.Temperature;
            TxtTemp.Text = data.Temperature.ToString("F0");
            
            if (data.Temperature > 900)
                PbTemp.Foreground = Brushes.Red;
            else
                PbTemp.Foreground = Brushes.Green;
            
            try
            {
                _sensor.CheckTelemetry(data);
                AddLog($"Норма. Высота: {data.Altitude}, Скорость: {data.Speed}, Темп: {data.Temperature}");
            }
            catch (OverheatException ex)
            {
                AddLog("!!! " + ex.Message);
                MessageBox.Show(ex.Message, "Внимание! Авария!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddLog(string message)
        {
            TxtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\n");
            TxtLog.ScrollToEnd();
        }
    }
}