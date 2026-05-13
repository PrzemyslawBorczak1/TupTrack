using System.Data.Common;
using TupTrack.Domain;
using TupTrack.UseCases.Repositories;
using Entities = TupTrack.Domain.Entities;
using Tables = TupTrack.Infrastructure.Tables;

namespace TupTrack.Infrastructure.Repositories
{
    public class RecordingRepository : IRecordingRepository
    {
        private readonly DatabaseContext _databaseContext;

        public RecordingRepository(DatabaseContext databaseContext)
        {
            _databaseContext = databaseContext;
        }


        public async Task AddRecording(Entities.Recording recording)
        {
            await _databaseContext.InitAsync();
            Tables.Recording rec = new(recording);
            await _databaseContext.Connection.InsertAsync(rec);

        }

        public async Task MarkAsFailed(Guid recordingId, string? failureReason = null)
        {
            await _databaseContext.InitAsync();
            var recording = await _databaseContext.Connection.GetAsync<Tables.Recording>(recordingId);
            if (recording != null)
            {
                if(string.IsNullOrEmpty(recording.Note))
                {
                    recording.Note = $"Failed: {failureReason}";
                }
                else
                {
                    recording.Note = recording.Note + $"\nFailed: {failureReason}";
                }
                recording.State = RecordingState.Failed;
                await _databaseContext.Connection.UpdateAsync(recording);
            }
        }

       


        public async Task<Entities.Room> GetRoomAsync(string roomName)
        {
            await _databaseContext.InitAsync();
            var room = await _databaseContext.Connection.GetAsync<Tables.Room>(roomName);
            return new Entities.Room(room.Name, room.Description);
        }



        public async Task MarkAsCompleted(Guid recordingId)
        {
            await _databaseContext.InitAsync();
            var recording = await _databaseContext.Connection.GetAsync<Tables.Recording>(recordingId);
            if (recording != null)
            {
               
                recording.State = RecordingState.Completed;
                await _databaseContext.Connection.UpdateAsync(recording);
            }
        }

        public async Task UpdateRecording(Guid recordingId, DateTime endTime, string? group, string? note)
        {
            await _databaseContext.InitAsync();
            var recording = await _databaseContext.Connection.GetAsync<Tables.Recording>(recordingId);
            if (recording != null)
            {
                recording.GroupName = group;
                recording.Note = note;
                recording.EndTime = endTime;
                await _databaseContext.Connection.UpdateAsync(recording);
            }
        }



        public async Task<Entities.Recording> GetRecording(Guid recordingId)
        {
            await _databaseContext.InitAsync();
            var recording = await _databaseContext.Connection.GetAsync<Tables.Recording>(recordingId);
            return recording.ToDomain();
        }
    }
}
