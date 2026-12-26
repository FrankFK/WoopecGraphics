using Woopec.Graphics.Avalonia.Converters;
using Woopec.Graphics.Interface.Dtos;
using Path = Avalonia.Controls.Shapes.Path;

namespace Woopec.Graphics.Avalonia.CanvasContent
{
    internal class CanvasFigures(ICanvas canvas)
    {
        // The core sends a shape only when it changes, even across hide/show.
        private readonly Dictionary<int, Path> _paths = new();

        public CanvasChildrenChange Update(ScreenFigure figure)
        {
            if (!_paths.TryGetValue(figure.ID, out var path))
            {
                path = new Path { ZIndex = 1, RenderTransformOrigin = RelativePoint.TopLeft };
                _paths.Add(figure.ID, path);
            }

            if (figure.Shape is DtoShape shape)
                path.Data = CreateGeometry(shape);
            else if (figure.Shape != null)
                throw new NotSupportedException($"Unsupported figure shape: {figure.Shape.Type}");

            if (!figure.IsVisible)
                return new(CanvasOperation.Remove, path);

            path.Fill = new SolidColorBrush(ColorConverter.ConvertDto(figure.FillColor));
            path.Stroke = figure.OutlineColor == null ? null
                : new SolidColorBrush(ColorConverter.ConvertDto(figure.OutlineColor));

            var position = CanvasConverter.ConvertToCanvasPoint(figure.Position, canvas.Bounds);
            Canvas.SetLeft(path, position.X);
            Canvas.SetTop(path, position.Y);
            // Shapes point north at rest. Turtle headings start east and increase counterclockwise.
            path.RenderTransform = new RotateTransform(90 - figure.Heading);
            return new(CanvasOperation.Add, path);
        }

        private static PathGeometry CreateGeometry(DtoShape shape)
        {
            var geometry = new PathGeometry { FillRule = FillRule.NonZero };
            foreach (var component in shape.Components)
            {
                var points = component.Polygon;
                if (points.Count == 0)
                    continue;

                var polygon = new PathFigure
                {
                    StartPoint = new Point(points[0].X, -points[0].Y),
                    IsClosed = true
                };
                for (var i = 1; i < points.Count; i++)
                    polygon.Segments!.Add(new LineSegment { Point = new Point(points[i].X, -points[i].Y) });
                geometry.Figures!.Add(polygon);
            }
            return geometry;
        }
    }
}
