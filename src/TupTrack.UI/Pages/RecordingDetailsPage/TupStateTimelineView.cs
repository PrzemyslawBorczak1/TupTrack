
using TupTrack.Domain.Entities;

namespace TupTrack.UI.Pages.RecordingDetailsPage
{
    public sealed class TupStateTimelineView : TimelineViewBase<TupStateEntity>
    {
        public static readonly BindableProperty TupStatesProperty = BindableProperty.Create(
            nameof(TupStates),
            typeof(IReadOnlyList<TupStateEntity>),
            typeof(TupStateTimelineView),
            null,
            propertyChanged: OnTupStatesChanged);

        public IReadOnlyList<TupStateEntity>? TupStates
        {
            get => (IReadOnlyList<TupStateEntity>?)GetValue(TupStatesProperty);
            set => SetValue(TupStatesProperty, value);
        }

        private static void OnTupStatesChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var view = (TupStateTimelineView)bindable;
            view.Items = (IReadOnlyList<TupStateEntity>?)newValue;
        }

        protected override DateTime GetFromTimestamp(TupStateEntity item) => item.FromTimestamp;

        protected override Color FillColor => Colors.MediumPurple;
    }
}
