using TupTrack.Domain.Entities;

namespace TupTrack.UseCases.Repositories
{
    public interface IRecordingRepository
    {
        public Task AddRecording(Recording recording);

        public  Task MarkAsFailed(Guid recordingId, string? failureReason);

        public Task MarkAsCompleted(Guid recordingId);

        public Task UpdateRecording(Guid recordingId, DateTime endTime, string? group, string? note);
        public Task<Room> GetRoomAsync(string roomName);
        public Task<Recording> GetRecording(Guid recordingId);

    }
}
