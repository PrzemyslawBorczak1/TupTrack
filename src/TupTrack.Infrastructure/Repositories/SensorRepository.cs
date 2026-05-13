
using TupTrack.UseCases.Repositories;


namespace TupTrack.Infrastructure.Repositories
{
    public class SensorRepository : ISensorRepository
    {

        private readonly DatabaseContext _databaseContext;
        public SensorRepository(DatabaseContext databaseContext)
        {
            _databaseContext = databaseContext;
        }

        public async Task Save(IEnumerable<TupTrack.Domain.Entities.SensorReading> readings)
        {
            await _databaseContext.InitAsync();
            await _databaseContext.Connection.InsertAllAsync(readings.Select(r => new Tables.SensorReading(r)));
            
        }



        public async Task<List<TupTrack.Domain.Entities.SensorReading>> GetSensorReadingsForRecording(Guid recordingId)
        {
            await _databaseContext.InitAsync();
            var readings = await _databaseContext.Connection.Table<Tables.SensorReading>()
                .Where(r => r.RecordingId == recordingId)
                .ToListAsync();

            return readings.Select(r => r.ToDomain()).ToList();
        }
    }
}
