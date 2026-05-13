
using TupTrack.Domain.Entities;

namespace TupTrack.UI.Pages.RecordingDetailsPage
{
    public sealed class RoomTimelineView : TimelineViewBase<RoomTimestamp>
    {
        public static readonly BindableProperty RoomTimestampsProperty = BindableProperty.Create(
            nameof(RoomTimestamps),
            typeof(IReadOnlyList<RoomTimestamp>),
            typeof(RoomTimelineView),
            null,
            propertyChanged: OnRoomTimestampsChanged);

        public IReadOnlyList<RoomTimestamp>? RoomTimestamps
        {
            get => (IReadOnlyList<RoomTimestamp>?)GetValue(RoomTimestampsProperty);
            set => SetValue(RoomTimestampsProperty, value);
        }

        private static void OnRoomTimestampsChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var view = (RoomTimelineView)bindable;
            view.Items = (IReadOnlyList<RoomTimestamp>?)newValue;
        }

        protected override DateTime GetFromTimestamp(RoomTimestamp item) => item.FromTimestamp;

        protected override Color FillColor => Colors.DeepSkyBlue;
    }
}
