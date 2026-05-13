using TupTrack.Domain.Entities;

namespace TupTrack.UseCases.DTOs;

public class RecordingDetailsDTO
{
    public List<TupStateEntity> TupStates { get; set; } = new();
    public List<RoomTimestamp> RoomTimestamps { get; set; } = new();
    public List<SensorReading> SensorReadings { get; set; } = new();
}
