
using TupTrack.Domain.Entities;

namespace TupTrack.UseCases.DTOs
{
    public class FinishRecordingDTO
    {
        public List<RoomTimestamp> roomTimestamps;
        public List<TupStateEntity> tupStates;
        public string? Group;
        public string? Note;
        public DateTime endTime;
        public Guid recordingId;

    }
}
