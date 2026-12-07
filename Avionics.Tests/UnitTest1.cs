using Avionics.Core;

namespace Avionics.Tests
{
    public class TelemetryTests
    {
        [Fact]
        public void CheckTelemetry_ShouldThrowOverheatException_WhenTempIsHigh()
        {
            var sensor = new SensorEmulator();
            var badData = new TelemetryData { Temperature = 1050 };
            
            Assert.Throws<OverheatException>(() => sensor.CheckTelemetry(badData));
        }
        
        [Fact]
        public void CheckTelemetry_ShouldNotThrow_WhenTempIsNormal()
        {
            var sensor = new SensorEmulator();
            var goodData = new TelemetryData { Temperature = 800 };
            
            var exception = Record.Exception(() => sensor.CheckTelemetry(goodData));
            
            Assert.Null(exception);
        }
    }
}