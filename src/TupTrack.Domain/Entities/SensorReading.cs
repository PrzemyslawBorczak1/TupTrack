

namespace TupTrack.Domain.Entities
{
    public class SensorReading
    {
        public Guid Id { get; private set; }
        public Guid RecordingId { get; set; }
        public uint Dimension { get; private set; }
        public SensorType SensorType { get; private set; }
        public DateTime Timestamp { get; private set; }
        public double Value { get; private set; }


        public SensorReading(Guid recordingId,SensorType sensorType, uint dimension, DateTime timestamp, double value)
        {
            Id = Guid.NewGuid();
            RecordingId = recordingId;
            SensorType = sensorType;
            Dimension = dimension;
            Timestamp = timestamp;
            Value = value;
        }
        public SensorReading(Guid id, Guid recordingId, SensorType sensorType, uint dimension, DateTime timestamp, double value)
        {
            Id = id;
            RecordingId = recordingId;
            SensorType = sensorType;
            Dimension = dimension;
            Timestamp = timestamp;
            Value = value;
        }
    }
}
