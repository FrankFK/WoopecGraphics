using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Animation;
using Avalonia.Controls.Shapes;
using Avalonia.Styling;
using Woopec.Graphics.Avalonia.Converters;
using Woopec.Graphics.Interface.Dtos;

namespace Woopec.Graphics.Avalonia.CanvasContent
{
    /// <summary>
    /// One instance of this class contains all Avalonia Lines which are shown in the Canvas
    /// </summary>
    internal class CanvasLines
    {
        private readonly ICanvas _canvas;

        private readonly List<Line> _lines;

        public CanvasLines(ICanvas canvas)
        {
            _canvas = canvas;
            _lines = new();
        }
        public CanvasChildrenChange Update(ScreenLine screenLine)
        {
            var line = CreateLine(screenLine);

            return new(CanvasOperation.Add, line);
        }

        public CanvasChildrenChange UpdateWithAnimation(ScreenLine screenLine, AnimationIsFinished finishedEvent)
        {
            var line = CreateLine(screenLine);

            // Get the relevant data from the ScreenLine object:
            var animation = screenLine.Animation;
            var effect = animation.Effects[0] as ScreenAnimationMovement;
            if (effect.AnimatedProperty != ScreenAnimationMovementProperty.Point2)
                throw new NotImplementedException();

            var animationStartPoint = CanvasConverter.ConvertToCanvasPoint(effect.StartValue, _canvas.Bounds);
            var animationEndPoint = CanvasConverter.ConvertToCanvasPoint(screenLine.Point2, _canvas.Bounds);


            // Create a matching Avalonia animation that animates the end point from animationStartPoint to animationEndPoint:
            var avaloniaAnimation = new Animation();
            avaloniaAnimation.Duration = TimeSpan.FromMilliseconds(effect.Milliseconds);
            avaloniaAnimation.FillMode = FillMode.Forward;

            var keyFrame1 = new KeyFrame();
            keyFrame1.Cue = new Cue(0.0);
            keyFrame1.Setters.Add(new Setter(Line.EndPointProperty, animationStartPoint));

            var keyFrame2 = new KeyFrame();
            keyFrame2.Cue = new Cue(1.0);
            keyFrame2.Setters.Add(new Setter(Line.EndPointProperty, animationEndPoint));

            avaloniaAnimation.Children.Add(keyFrame1);
            avaloniaAnimation.Children.Add(keyFrame2);

            // Wiring up finishedEvent comes later. Note: style-based animations have no completion callback; for that we will need RunAsync instead.
            // avaloniaAnimation.Easing = new MyEasing("line1");

            // "Trick" from repos\Avalonia\tests\Avalonia.Base.UnitTests\Styling\StyleTests.cs: Adding the animation to a Style starts it automatically once the line is styled (on Children.Add).
            var style = new Style(x => x.OfType<Line>());
            style.Animations.Add(avaloniaAnimation);
            line.Styles.Add(style);



            // From the WPF code:
            /*
            var lineXAnimation = new DoubleAnimation
            {
                From = animationStartPoint.X,
                To = line.X2,
                Duration = new Duration(TimeSpan.FromMilliseconds(effect.Milliseconds))
            };
            line.BeginAnimation(Line.X2Property, lineXAnimation);
            var lineYAnimation = new DoubleAnimation
            {
                From = animationStartPoint.Y,
                To = line.Y2,
                Duration = new Duration(TimeSpan.FromMilliseconds(effect.Milliseconds))
            };
            lineYAnimation.Completed += (sender, args) => finishedEvent(screenLine.GroupID, screenLine.ID);
            line.BeginAnimation(Line.Y2Property, lineYAnimation);   // We do not use HandoffBehavior.Compose, therefore we hopefully do not have to reset the animation to null (as described in https://docs.microsoft.com/de-de/dotnet/desktop/wpf/graphics-multimedia/animation-tips-and-tricks?view=netframeworkdesktop-4.8)
            */

            return new(CanvasOperation.Add, line);
        }


        private Line CreateLine(ScreenLine screenLine)
        {
            while (_lines.Count <= screenLine.ID)
            {
                _lines.Add(new Line());
            }

            var line = _lines[screenLine.ID];
            line.Stroke = new SolidColorBrush(ColorConverter.ConvertDto(screenLine.Color));

            line.StartPoint = CanvasConverter.ConvertToCanvasPoint(screenLine.Point1, _canvas.Bounds);
            line.EndPoint = CanvasConverter.ConvertToCanvasPoint(screenLine.Point2, _canvas.Bounds);

            line.StrokeThickness = 1;

            return line;
        }
    }
}
