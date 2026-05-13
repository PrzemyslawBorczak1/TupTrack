using System;
using System.Collections.Generic;
using System.Text;

namespace TupTrack.Infrastructure.Tables
{
    public class SensorReading
    {
        [SQLite.PrimaryKey]
        public Guid Id { get; set; }
        public Guid RecordingId { get; set; }
        public Domain.SensorType SensorType { get; set; }
        public uint Dimension { get; set; }
        public DateTime Timestamp { get; set; }
        public double Value { get; set; }

        public SensorReading() { }

        public SensorReading(TupTrack.Domain.Entities.SensorReading reading) 
        {
            Id = reading.Id;
            RecordingId = reading.RecordingId;
            Timestamp = reading.Timestamp;
            Value = reading.Value;
            SensorType = reading.SensorType;
            Dimension = reading.Dimension;
        }

        public TupTrack.Domain.Entities.SensorReading ToDomain() => new TupTrack.Domain.Entities.SensorReading(Id, RecordingId, SensorType, Dimension, Timestamp, Value);

    }
}
