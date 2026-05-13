using TupTrack.Domain.Entities;
using TupTrack.UseCases.DTOs;
using TupTrack.UseCases.Repositories;
using TupTrack.UseCases.SensorCoordinator;


namespace TupTrack.UseCases.Handlers;

public class StartRecordingHandler 
{
    ISensorCoordinator _sensorCoordinator;
    IRecordingRepository _recordingRepository;
    public StartRecordingHandler(ISensorCoordinator sensorCoordinator, IRecordingRepository recordingRepository)
    {
        _sensorCoordinator = sensorCoordinator;
        _recordingRepository = recordingRepository;
    }

    public async Task<Guid> Handle(StartRecordingDTO startRecordingDTO)
    {

        var recording = new Recording(startRecordingDTO.StartTime, startRecordingDTO.DeviceSpec, startRecordingDTO.GroupName);


        await _recordingRepository.AddRecording(recording);

        try
        {
            _sensorCoordinator.SetSpeed(startRecordingDTO.SensorSpeed);
            _sensorCoordinator.Start();
        }
        catch (Exception ex)
        {
            await _recordingRepository.MarkAsFailed(recording.Id, ex.Message);
        }

        return recording.Id;


    }
}
