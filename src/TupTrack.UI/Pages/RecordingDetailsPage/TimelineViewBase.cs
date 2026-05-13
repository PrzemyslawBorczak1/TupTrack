using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace TupTrack.UI.Pages.RecordingDetailsPage
{
    public abstract class TimelineViewBase<TItem> : GraphicsView
    {
        private const float Padding = 8f;
        private const float BarGap = 6f;
        private const float CornerRadius = 6f;

        protected static readonly BindableProperty ItemsProperty = BindableProperty.Create(
            nameof(Items),
            typeof(IReadOnlyList<TItem>),
            typeof(TimelineViewBase<TItem>),
            null,
            propertyChanged: OnItemsChanged);

        public static readonly BindableProperty EndTimeProperty = BindableProperty.Create(
            nameof(EndTime),
            typeof(DateTime?),
            typeof(TimelineViewBase<TItem>),
            null,
            propertyChanged: OnEndTimeChanged);

        public IReadOnlyList<TItem>? Items
        {
            get => (IReadOnlyList<TItem>?)GetValue(ItemsProperty);
            set => SetValue(ItemsProperty, value);
        }

        public DateTime? EndTime
        {
            get => (DateTime?)GetValue(EndTimeProperty);
            set => SetValue(EndTimeProperty, value);
        }

        protected TimelineViewBase()
        {
            Drawable = new TimelineDrawable(this);
        }

        protected abstract DateTime GetFromTimestamp(TItem item);

        protected abstract Color FillColor { get; }

        private static void OnItemsChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var view = (TimelineViewBase<TItem>)bindable;

            if (oldValue is INotifyCollectionChanged oldCollection)
            {
                oldCollection.CollectionChanged -= view.OnItemsCollectionChanged;
            }

            if (newValue is INotifyCollectionChanged newCollection)
            {
                newCollection.CollectionChanged += view.OnItemsCollectionChanged;
            }

            view.Invalidate();
        }

        private static void OnEndTimeChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ((TimelineViewBase<TItem>)bindable).Invalidate();
        }

        private void OnItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            Invalidate();
        }

        private sealed class TimelineDrawable : IDrawable
        {
            private readonly TimelineViewBase<TItem> _view;

            public TimelineDrawable(TimelineViewBase<TItem> view)
            {
                _view = view;
            }

            public void Draw(ICanvas canvas, RectF dirtyRect)
            {
                var items = _view.Items;
                if (items is null || items.Count == 0)
                {
                    return;
                }

                var ordered = items.OrderBy(_view.GetFromTimestamp).ToList();
                var finalEnd = _view.EndTime ?? _view.GetFromTimestamp(ordered[^1]);
                var firstStart = _view.GetFromTimestamp(ordered[0]);
                var totalDuration = finalEnd - firstStart;

                if (totalDuration.TotalMilliseconds <= 0)
                {
                    return;
                }

                var segments = new List<TimeSpan>(ordered.Count);
                for (var i = 0; i < ordered.Count; i++)
                {
                    var start = _view.GetFromTimestamp(ordered[i]);
                    var end = i + 1 < ordered.Count
                        ? _view.GetFromTimestamp(ordered[i + 1])
                        : finalEnd;

                    var duration = end - start;
                    if (duration.TotalMilliseconds > 0)
                    {
                        segments.Add(duration);
                    }
                }

                if (segments.Count == 0)
                {
                    return;
                }

                var left = dirtyRect.Left + Padding;
                var right = dirtyRect.Right - Padding;
                var top = dirtyRect.Top + Padding;
                var bottom = dirtyRect.Bottom - Padding;
                var height = Math.Max(0, bottom - top);
                var totalWidth = Math.Max(0, right - left);

                var totalGap = BarGap * (segments.Count - 1);
                var availableWidth = Math.Max(0, totalWidth - totalGap);
                var currentX = left;

                canvas.FillColor = _view.FillColor;

                foreach (var duration in segments)
                {
                    var ratio = duration.TotalMilliseconds / totalDuration.TotalMilliseconds;
                    var barWidth = (float)(availableWidth * ratio);
                    if (barWidth <= 0)
                    {
                        continue;
                    }

                    var rect = new RectF(currentX, top, barWidth, height);
                    canvas.FillRoundedRectangle(rect, CornerRadius);

                    currentX += barWidth + BarGap;
                }
            }
        }
    }
}
