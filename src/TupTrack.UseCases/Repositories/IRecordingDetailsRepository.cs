
using TupTrack.Domain.Entities;

namespace TupTrack.UseCases.Repositories
{
    public interface IRecordingDetailsRepository
    {
        public Task<List<TupStateEntity>> GetTupStateTimestampsForRecording(Guid recordingId);
        public Task<List<RoomTimestamp>> GetRoomTimestampsForRecording(Guid recordingId);

        public Task AddRoomTimestamps(List<RoomTimestamp> roomTimestamps);
        public Task AddTupStates(List<TupStateEntity> tupStates);
    }
}
