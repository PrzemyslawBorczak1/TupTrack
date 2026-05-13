using TupTrack.UseCases.Repositories;
using Entities = TupTrack.Domain.Entities;
using Tables = TupTrack.Infrastructure.Tables;

namespace TupTrack.Infrastructure.Repositories
{
    public class RecordingDetailsRepository : IRecordingDetailsRepository
    {
        private readonly DatabaseContext _databaseContext;

        public RecordingDetailsRepository(DatabaseContext databaseContext)
        {
            _databaseContext = databaseContext;
        }

        public async Task<List<TupTrack.Domain.Entities.TupStateEntity>> GetTupStateTimestampsForRecording(Guid recordingId)
        {
            await _databaseContext.InitAsync();

            var rows = await _databaseContext.Connection
                .Table<TupTrack.Infrastructure.Tables.TupStateEntity>()
                .Where(e => e.RecordingId == recordingId)
                .ToListAsync();

            return rows
                .Select(e => new TupTrack.Domain.Entities.TupStateEntity(
                    e.Id,
                    e.RecordingId,
                    e.State,
                    e.FromTimestamp,
                    e.Description))
                .ToList();
        }

        public async Task<List<TupTrack.Domain.Entities.RoomTimestamp>> GetRoomTimestampsForRecording(Guid recordingId)
        {
            await _databaseContext.InitAsync();
            var rows = await _databaseContext.Connection
                .Table<TupTrack.Infrastructure.Tables.RoomTimestamp>()
                .Where(e => e.RecordingId == recordingId)
                .ToListAsync();

            return rows
                .Select(e => new TupTrack.Domain.Entities.RoomTimestamp(
                    e.Id,
                    e.RoomName,
                    e.RecordingId,
                    e.Timestamp,
                    e.Description))
                .ToList();
        }



        public async Task AddRoomTimestamps(List<Entities.RoomTimestamp> roomTimestamps)
        {
            await _databaseContext.InitAsync();

            await _databaseContext.Connection.InsertAllAsync(roomTimestamps.Select(rt => new Tables.RoomTimestamp(rt)));
            
        }
        public async Task AddTupStates(List<Entities.TupStateEntity> tupStates)
        {
            await _databaseContext.InitAsync();

            await _databaseContext.Connection.InsertAllAsync(tupStates.Select(t => new Tables.TupStateEntity(t)));
        }

    }
}
