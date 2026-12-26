using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Woopec.Graphics.Interface.Dtos;
using Path = Avalonia.Controls.Shapes.Path;

namespace Woopec.Graphics.Avalonia.UnitTests
{
    public class CanvasFiguresTest
    {
        private static ScreenFigure Figure(int id) => new(id)
        {
            Position = new DtoVec2D(30, 20),
            FillColor = new DtoColor(10, 20, 30, 255),
            OutlineColor = new DtoColor(40, 50, 60, 255),
            IsVisible = true,
            Shape = new DtoShape
            {
                Components = { new DtoShapeComponent
                {
                    Polygon = new() { new(0, 5), new(4, -3), new(-4, -3) }
                } }
            }
        };

        [Fact]
        public void Update_PlacesTheTurtleAtItsPositionAndRotatesAroundItsOrigin()
        {
            var canvas = new Canvas();
            canvas.Measure(new Size(400, 300));
            canvas.Arrange(new Rect(0, 0, 400, 300));
            var writer = new AvaloniaScreenObjectWriter(canvas);

            writer.Update(Figure(1));

            var path = Assert.IsType<Path>(Assert.Single(canvas.Children));
            Assert.Equal(230, Canvas.GetLeft(path));
            Assert.Equal(130, Canvas.GetTop(path));
            Assert.Equal(RelativePoint.TopLeft, path.RenderTransformOrigin);
            Assert.Equal(90, Assert.IsType<RotateTransform>(path.RenderTransform).Angle);
            Assert.Equal(Color.FromRgb(10, 20, 30), Assert.IsType<SolidColorBrush>(path.Fill).Color);
            Assert.Equal(Color.FromRgb(40, 50, 60), Assert.IsType<SolidColorBrush>(path.Stroke).Color);
            var polygon = Assert.Single(Assert.IsType<PathGeometry>(path.Data).Figures!);
            Assert.Equal(new Point(0, -5), polygon.StartPoint);
            Assert.True(polygon.IsClosed);
            Assert.Equal(2, polygon.Segments!.Count);
        }

        [Fact]
        public void Update_ReplacesTheShapeWithoutAddingAnotherTurtle()
        {
            var canvas = new Canvas();
            var writer = new AvaloniaScreenObjectWriter(canvas);
            var turtle = Figure(1);
            writer.Update(turtle);
            var path = Assert.IsType<Path>(Assert.Single(canvas.Children));
            var original = path.Data;

            var shape = new DtoShape();
            shape.Components.Add(new DtoShapeComponent { Polygon = new() });
            shape.Components.Add(new DtoShapeComponent { Polygon = new() { new(4, 6), new(1, 0), new(1, 2) } });
            turtle.Shape = shape;
            writer.Update(turtle);

            Assert.Same(path, Assert.Single(canvas.Children));
            Assert.NotSame(original, path.Data);
            var polygon = Assert.Single(Assert.IsType<PathGeometry>(path.Data).Figures!);
            Assert.Equal(new Point(4, -6), polygon.StartPoint);
        }

        [Fact]
        public void Update_KeepsTheShapeAcrossMovementAndHideShowForOneTurtle()
        {
            var canvas = new Canvas();
            var writer = new AvaloniaScreenObjectWriter(canvas);
            var first = Figure(1);
            writer.Update(first);
            var path = Assert.IsType<Path>(Assert.Single(canvas.Children));
            var shape = path.Data;
            writer.Update(Figure(2));

            first.Shape = null;
            first.Position = new DtoVec2D(-10, 12);
            first.Heading = 90;
            writer.Update(first);
            Assert.Equal(2, canvas.Children.Count);
            Assert.Equal(-10, Canvas.GetLeft(path));
            Assert.Equal(0, Assert.IsType<RotateTransform>(path.RenderTransform).Angle);

            first.IsVisible = false;
            writer.Update(first);
            Assert.NotSame(path, Assert.Single(canvas.Children));
            first.IsVisible = true;
            writer.Update(first);
            Assert.Contains(path, canvas.Children);
            Assert.Same(shape, path.Data);
        }
    }
}
