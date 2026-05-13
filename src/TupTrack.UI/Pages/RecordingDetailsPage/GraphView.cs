using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace TupTrack.UI.Pages.RecordingDetailsPage
{
    public sealed class GraphView : GraphicsView
    {
        public static readonly BindableProperty ReadingsProperty = BindableProperty.Create(
            nameof(Readings),
            typeof(IReadOnlyList<SensorReadingPoint>),
            typeof(GraphView),
            null,
            propertyChanged: OnReadingsChanged);

        public IReadOnlyList<SensorReadingPoint>? Readings
        {
            get => (IReadOnlyList<SensorReadingPoint>?)GetValue(ReadingsProperty);
            set => SetValue(ReadingsProperty, value);
        }

        public GraphView()
        {
            Drawable = new GraphDrawable(this);
        }

        private static void OnReadingsChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ((GraphView)bindable).Invalidate();
        }

        private sealed class GraphDrawable : IDrawable
        {
            private const float Padding = 6f;
            private readonly GraphView _view;

            public GraphDrawable(GraphView view)
            {
                _view = view;
            }

            public void Draw(ICanvas canvas, RectF dirtyRect)
            {
                var points = _view.Readings;
                if (points is null || points.Count < 2)
                {
                    return;
                }

                var minTime = points.Min(p => p.Time.Ticks);
                var maxTime = points.Max(p => p.Time.Ticks);
                if (minTime == maxTime)
                {
                    maxTime = minTime + 1;
                }

                var minValue = points.Min(p => p.Value);
                var maxValue = points.Max(p => p.Value);
                if (Math.Abs(maxValue - minValue) < double.Epsilon)
                {
                    maxValue = minValue + 1;
                }

                var left = dirtyRect.Left + Padding;
                var right = dirtyRect.Right - Padding;
                var top = dirtyRect.Top + Padding;
                var bottom = dirtyRect.Bottom - Padding;

                canvas.StrokeColor = Colors.DeepSkyBlue;
                canvas.StrokeSize = 2;

                var previous = MapPoint(points[0]);
                for (var i = 1; i < points.Count; i++)
                {
                    var current = MapPoint(points[i]);
                    canvas.DrawLine(previous, current);
                    previous = current;
                }

                PointF MapPoint(SensorReadingPoint point)
                {
                    var timeRatio = (point.Time.Ticks - minTime) / (double)(maxTime - minTime);
                    var valueRatio = (point.Value - minValue) / (maxValue - minValue);

                    var x = left + (float)(timeRatio * (right - left));
                    var y = bottom - (float)(valueRatio * (bottom - top));

                    return new PointF(x, y);
                }
            }
        }
    }
}
