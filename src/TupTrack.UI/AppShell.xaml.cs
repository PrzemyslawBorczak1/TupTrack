using TupTrack.UI.Pages.RecordingDetailsPage;
using TupTrack.Domain;


namespace TupTrack.UI;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute(nameof(RecordingDetailsPage), typeof(RecordingDetailsPage));
	}

   
}
