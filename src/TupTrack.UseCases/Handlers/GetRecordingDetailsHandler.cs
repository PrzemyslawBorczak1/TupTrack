using TupTrack.Domain.Entities;
using TupTrack.UseCases.DTOs;
using TupTrack.UseCases.Repositories;

namespace TupTrack.UseCases.Handlers
{
    public class GetRecordingDetailsHandler
    {
        private readonly IRecordingDetailsRepository _recordingDetailsRepository;
        private readonly ISensorRepository _sensorRepository;

        public GetRecordingDetailsHandler(IRecordingDetailsRepository recordingDetailsRepository, ISensorRepository sensorRepository)
        {
            _recordingDetailsRepository = recordingDetailsRepository;
            _sensorRepository = sensorRepository;
        }

        public async Task<RecordingDetailsDTO> Handle(Guid recordingId)
        {
            var tupStates = await _recordingDetailsRepository.GetTupStateTimestampsForRecording(recordingId);
            var roomTimestamps = await _recordingDetailsRepository.GetRoomTimestampsForRecording(recordingId);
            var sensorReadings = await _sensorRepository.GetSensorReadingsForRecording(recordingId);

            return new RecordingDetailsDTO
            {
                TupStates = tupStates,
                RoomTimestamps = roomTimestamps,
                SensorReadings = sensorReadings
            };
        }
    }
}
