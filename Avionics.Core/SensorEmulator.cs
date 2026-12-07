using System;
using System.IO;

namespace Avionics.Core
{
    public class SensorEmulator
    {
        private Random _random = new Random();
        private string _logFilePath = "telemetry_log.txt";
        
        public TelemetryData GetNextReading()
        {
            return new TelemetryData
            {
                Altitude = _random.Next(0, 12000),
                Speed = _random.Next(0, 900),
                Temperature = _random.Next(600, 1200) 
            };
        }
        
        public void CheckTelemetry(TelemetryData data)
        {
            if (data.Temperature > 1000)
            {
                string errorMsg = $"КРИТИЧЕСКАЯ ОШИБКА: Перегрев! Температура {data.Temperature}°C";
                LogToFile(errorMsg);
                throw new OverheatException(errorMsg);
            }
        }
        
        public void LogToFile(string message)
        {
            string logEntry = $"[{DateTime.Now:HH:mm:ss}] {message}\n";
            File.AppendAllText(_logFilePath, logEntry);
        }
    }
}
