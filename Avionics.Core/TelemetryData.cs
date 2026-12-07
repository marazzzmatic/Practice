using System;

namespace Avionics.Core
{
    public class TelemetryData
    {
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public double Altitude { get; set; }
        public double Speed { get; set; }
        public double Temperature { get; set; }
    }
}