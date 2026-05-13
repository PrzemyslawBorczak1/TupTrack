using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;
using TupTrack.Domain;
using TupTrack.Domain.Entities;
using TupTrack.UseCases.DTOs;
using TupTrack.UseCases.Handlers;

namespace TupTrack.UI.Pages.MainPage
{
    public partial class MainPageViewModel : ObservableObject
    {
        private StartRecordingHandler _startRecordingHandler;
        private GetRecordingOptionsHandler _getRecordingOptionsHandler;
        private FinishRecordingHandler _finishRecordingHandler;


        [ObservableProperty]
        private TupState tupState = TupState.Flat;

        [ObservableProperty]
        private string chosenRoom = "";

        [ObservableProperty]
        private Domain.SensorSpeed chosenSpeedSensor = Domain.SensorSpeed.Fast;

        [ObservableProperty]
        private string chosenGroup = "";


        [ObservableProperty]
        private string note = "Note";

        public bool IsRecording => recordingId != null;
        public bool IsNotRecording => recordingId == null;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsRecording))]
        [NotifyPropertyChangedFor(nameof(IsNotRecording))]

        private Guid? recordingId;

        public ObservableCollection<string> Rooms { get; private set; } = new ObservableCollection<string>();
        public ObservableCollection<Domain.SensorSpeed> SpeedSensor { get; } = new ObservableCollection<Domain.SensorSpeed>
        {
            Domain.SensorSpeed.Default,
            Domain.SensorSpeed.Slow,
            Domain.SensorSpeed.Medium,
            Domain.SensorSpeed.Fast,
        };
        public ObservableCollection<string> Groups { get; private set; } = new ObservableCollection<string>();

        public ObservableCollection<TupStateEntity> ChosenTupStates { get; } = new();
        public ObservableCollection<RoomTimestamp> ChosenRooms { get; } = new();

        [RelayCommand]
        private void SetTupState(TupState state)
        {
            TupState = state;
            if (RecordingId is not null)
                ChosenTupStates.Add(new TupStateEntity(RecordingId.Value, state, DateTime.Now));

        }



        partial void OnChosenRoomChanged(string value)
        {
            if (value is null)
            {
                return;
            }
            if (recordingId is not null)
                ChosenRooms.Add(new RoomTimestamp(value, recordingId.Value, DateTime.Now));
        }



        partial void OnChosenGroupChanged(string value)
        {
            Debug.WriteLine(ChosenGroup);
        }

        partial void OnChosenSpeedSensorChanged(Domain.SensorSpeed value)
        {
            Debug.WriteLine(ChosenSpeedSensor);
        }


        public MainPageViewModel(StartRecordingHandler startRecordingHandler, GetRecordingOptionsHandler getRecordingOptionsHandler, FinishRecordingHandler finishRecordingHandler)
        {
            _startRecordingHandler = startRecordingHandler;
            _getRecordingOptionsHandler = getRecordingOptionsHandler;
            _finishRecordingHandler = finishRecordingHandler;
        }

        public async Task LoadOptions()
        {
            var options = await _getRecordingOptionsHandler.Handle();

            Rooms.Clear();
            foreach (var s in options.Rooms)
            {
                Rooms.Add(s);
            }

            Groups.Clear();
            foreach (var s in options.Groups)
            {
                Groups.Add(s);
            }

        }



        [RelayCommand]
        public async Task StartRecording()
        {
            if (IsRecording)
                return;

            try
            {
                if (string.IsNullOrEmpty(ChosenRoom))
                    throw new ArgumentException("Choose inital room");


                var startRecordingDTO = new StartRecordingDTO
                {
                    StartTime = DateTime.Now,
                    SensorSpeed = ChosenSpeedSensor,
                    GroupName = ChosenGroup,
                    DeviceSpec = BuildDeviceSpec()

                };

                RecordingId = await _startRecordingHandler.Handle(startRecordingDTO);

                ChosenTupStates.Add(new TupStateEntity(RecordingId.Value, TupState, startRecordingDTO.StartTime));

                if (!string.IsNullOrWhiteSpace(ChosenRoom))
                {
                    ChosenRooms.Add(new RoomTimestamp(ChosenRoom, RecordingId.Value, startRecordingDTO.StartTime));
                }


            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlertAsync(
                    "Error",
                    $"Error starting recording: {ex.Message}",
                    "OK");
            }
        }

        private static string BuildDeviceSpec()
        {
            var displayInfo = DeviceDisplay.Current.MainDisplayInfo;

            return $"{DeviceInfo.Platform} {DeviceInfo.VersionString} | {DeviceInfo.Manufacturer} {DeviceInfo.Model} | {DeviceInfo.Name} | {DeviceInfo.Idiom} | {DeviceInfo.DeviceType} | {displayInfo.Width}x{displayInfo.Height} @{displayInfo.Density:0.##}x {displayInfo.Orientation}";
        }

        [RelayCommand]
        public async Task StopRecording()
        {
            if (IsNotRecording)
                return;


            var finishRecordingDto = new FinishRecordingDTO()
            {
                roomTimestamps = ChosenRooms.ToList(),
                tupStates = ChosenTupStates.ToList(),
                Group = ChosenGroup,
                Note = Note,
                endTime = DateTime.Now,
                recordingId = RecordingId!.Value,
            };
            try
            {
                await _finishRecordingHandler.Handle(finishRecordingDto);
            }
            catch (Exception ex)
            {
                await Application.Current!.MainPage!.DisplayAlertAsync(
                "Error",
                $"Error ending recording: {ex.Message}",
                "OK");
            }


            RecordingId = null;
            ChosenTupStates.Clear();
            ChosenRooms.Clear();

        }

    }
}
