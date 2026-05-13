using TupTrack.Domain.Entities;
using TupTrack.UseCases.DTOs;
using TupTrack.UseCases.Repositories;
using TupTrack.UseCases.SensorCoordinator;

namespace TupTrack.UseCases.Handlers
{
    public class FinishRecordingHandler
    {
        IRecordingRepository _recordingRepository;
        IRecordingDetailsRepository _recordingDetailsRepository;
        ISensorCoordinator _sensorCoordinator;
        public FinishRecordingHandler(
            IRecordingRepository recordingRepository,
            IRecordingDetailsRepository recordingDetailsRepository,
            ISensorCoordinator sensorCoordinator)
        {
            _recordingRepository = recordingRepository;
            _recordingDetailsRepository = recordingDetailsRepository;
            _sensorCoordinator = sensorCoordinator;
        }


        public async Task Handle(FinishRecordingDTO dto)
        {

            try
            {
                ValidateDto(dto);
                var recording = await _recordingRepository.GetRecording(dto.recordingId);
                ValidateRecording(recording, dto);

                await _recordingDetailsRepository.AddTupStates(dto.tupStates);
                await _recordingDetailsRepository.AddRoomTimestamps(dto.roomTimestamps);

                await _sensorCoordinator.Save(dto.recordingId);
                await _recordingRepository.UpdateRecording(dto.recordingId, dto.endTime, dto.Group, dto.Note);
                await _recordingRepository.MarkAsCompleted(dto.recordingId);
            }
            catch (Exception e)
            {
                var message = $"Couldnt complete recording: {e.Message}";
                if(dto.recordingId != Guid.Empty)
                    await _recordingRepository.MarkAsFailed(dto.recordingId, message);
                throw new Exception(message, e);
            }
            finally
            {
                _sensorCoordinator.Stop();
            }
        }

        private static void ValidateDto(FinishRecordingDTO dto)
        {
            if (dto.tupStates.Count == 0)
                throw new ArgumentException("Can't be no TupStates");

            if (dto.roomTimestamps.Count == 0)
                throw new ArgumentException("Can't be no RoomTimestamps");
        }

        private static void ValidateRecording(Recording recording, FinishRecordingDTO dto)
        {
            var firstTupState = dto.tupStates[0];
            var firstRoomTimestamp = dto.roomTimestamps[0];

            if (recording.StartTime != firstTupState.FromTimestamp)
                throw new Exception("TupState has to start with the same timestamp as recording");

            if (recording.StartTime != firstRoomTimestamp.FromTimestamp)
                throw new Exception("RoomTimestamp has to start with the same timestamp as recording");

            if (dto.tupStates.Any(e => e.RecordingId != recording.Id))
                throw new Exception("TupStates needs to have the same recording id as recording");

            if (dto.roomTimestamps.Any(e => e.RecordingId != recording.Id))
                throw new Exception("RoomTimestamps needs to have the same recording id as recording");

            if (dto.roomTimestamps.Any(rt => rt.FromTimestamp > dto.endTime) || dto.tupStates.Any(ts => ts.FromTimestamp > dto.endTime))
                throw new Exception("RoomTimestamps needs to have the same recording id as recording");
        }
    }
}
