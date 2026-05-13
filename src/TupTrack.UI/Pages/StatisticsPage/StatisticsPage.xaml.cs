using TupTrack.UI.Pages.RecordingDetailsPage;
using TupTrack.UseCases.DTOs;

namespace TupTrack.UI.Pages.StatisticsPage;

public partial class StatisticsPage : ContentPage
{
    public StatisticsPage(StatisticsPageViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }


    private async void OnAppearance(object? sender, EventArgs e)
    {
        if (BindingContext is StatisticsPageViewModel vm)
            vm.LoadSummaries();
    }

    private async void OnRecordingSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not RecordingSummaryDTO selected)
        {
            return;
        }

        ((CollectionView)sender!).SelectedItem = null;

        await Shell.Current.GoToAsync(
            nameof(RecordingDetailsPage),
            new Dictionary<string, object?>
            {
                ["RecordingId"] = selected.Id.ToString(),
                ["EndRecording"] = selected.EndTime?.ToString("O"),
                ["Note"] = selected.Note,
                ["GroupName"] = selected.GroupName,
                ["DeviceSpec"] = selected.DeviceSpec,
            });
    }
}