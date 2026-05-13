
using TupTrack.Domain;
using TupTrack.UseCases.SensorCoordinator;

namespace TupTrack.UseCases.DTOs
{
    public class StartRecordingDTO
    {
        public DateTime StartTime { get; set; }
        public string? GroupName { get; set; }
        public SensorSpeed SensorSpeed { get; set; } = SensorSpeed.Fast;
        public string DeviceSpec { get; set; } = string.Empty;

    }
}
