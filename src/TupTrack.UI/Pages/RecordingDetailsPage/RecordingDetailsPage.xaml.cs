namespace TupTrack.UI.Pages.RecordingDetailsPage;

[QueryProperty(nameof(_RecordingIdValue), "RecordingId")]
[QueryProperty(nameof(_EndRecording), "EndRecording")]
[QueryProperty(nameof(Note), "Note")]
[QueryProperty(nameof(GroupName), "GroupName")]
[QueryProperty(nameof(DeviceSpec), "DeviceSpec")]
public partial class RecordingDetailsPage : ContentPage
{

    public string? _RecordingIdValue
    {
        get;
        set
        {
            RecordingId = Guid.TryParse(value, out var ret) ? ret : null;
        }
    }

    public string? _EndRecording
    {
        get;
        set
        {
            EndRecording = DateTime.TryParseExact(
                value,
                "O",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.RoundtripKind,
                out var ret) ? ret : null;
        }
    }


    public Guid? RecordingId { get; private set; }
    public DateTime? EndRecording { get; private set; }

    public string? Note { get;  set; }
    public string? GroupName { get; set; }
    public string? DeviceSpec { get; set; }

    public RecordingDetailsPage(RecordingDetailsPageViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;

    }

    private async void OnAppearance(object? sender, EventArgs e)
    {

        if (BindingContext is RecordingDetailsPageViewModel vm)
        {
            vm.RecordingId = RecordingId;
            vm.Note = Note ?? string.Empty;
            vm.EndRecording = EndRecording;
            vm.GroupName = GroupName;
            vm.DeviceSpec = DeviceSpec;

            if (RecordingId is not null)
            {
                await vm.LoadRecordingDetails(RecordingId.Value);
            }
        }
    }
}