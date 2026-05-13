using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using TupTrack.Domain.Entities;
using TupTrack.UseCases.Handlers;
using TupTrack.Domain;


namespace TupTrack.UI.Pages.RecordingDetailsPage
{

    public sealed class SensorReadingPoint
    {
        public DateTime Time { get; init; }
        public double Value { get; init; }
    }

    public sealed class SensorSeries
    {
        public SensorType SensorType { get; init; }
        public uint Dimension { get; init; }
        public string Name => $"{SensorType} ({Dimension})";
        public IReadOnlyList<SensorReadingPoint> Readings { get; init; } = [];
    }
    public partial class RecordingDetailsPageViewModel : ObservableObject
    {
        private readonly GetRecordingDetailsHandler _getRecordingDetailsHandler;

        public ObservableCollection<TupStateEntity> TupStates { get; } = new();
        public ObservableCollection<RoomTimestamp> RoomTimestamps { get; } = new();
        public ObservableCollection<SensorSeries> SensorSeries { get; } = new();

        [ObservableProperty]
        private Guid? recordingId;

        [ObservableProperty]
        private string? note;

        [ObservableProperty]
        private DateTime? endRecording;

        [ObservableProperty]
        private string? groupName;

        [ObservableProperty]
        private string? deviceSpec;


        public RecordingDetailsPageViewModel(GetRecordingDetailsHandler getRecordingDetailsHandler)
        {
            _getRecordingDetailsHandler = getRecordingDetailsHandler;
        }

        public async Task LoadRecordingDetails(Guid recordingId)
        {
            var details = await _getRecordingDetailsHandler.Handle(recordingId);

            TupStates.Clear();
            foreach (var tupState in details.TupStates)
            {
                TupStates.Add(tupState);
            }

            RoomTimestamps.Clear();
            foreach (var roomTimestamp in details.RoomTimestamps)
            {
                RoomTimestamps.Add(roomTimestamp);
            }

            SensorSeries.Clear();
            var series = details.SensorReadings
                .GroupBy(reading => (reading.SensorType, reading.Dimension))
                .Select(group => new SensorSeries
                {
                    SensorType = group.Key.SensorType,
                    Dimension = group.Key.Dimension,
                    Readings = group
                        .OrderBy(reading => reading.Timestamp)
                        .Select(reading => new SensorReadingPoint
                        {
                            Time = reading.Timestamp,
                            Value = reading.Value,
                        })
                        .ToList()
                });

            foreach (var item in series)
            {
                SensorSeries.Add(item);
            }
        }

      
    }
}
