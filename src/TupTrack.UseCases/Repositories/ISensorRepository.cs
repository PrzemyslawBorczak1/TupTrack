
using TupTrack.Domain.Entities;

namespace TupTrack.UseCases.Repositories
{
    public interface ISensorRepository
    {
        public Task Save(IEnumerable<SensorReading> readings); 
        public Task<List<SensorReading>> GetSensorReadingsForRecording(Guid recordingId);
    }
}
