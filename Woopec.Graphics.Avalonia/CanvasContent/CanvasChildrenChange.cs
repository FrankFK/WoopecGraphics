using System.Threading.Tasks;
using Avalonia.Controls.Shapes;

namespace Woopec.Graphics.Avalonia.CanvasContent
{
    /// <summary>
    /// One instance of this class describes a change of the children of the canvas:
    /// the operation to perform and the element it applies to.
    /// </summary>
    /// <param name="Operation">The operation to perform on the canvas children.</param>
    /// <param name="Element">The Avalonia element the operation applies to.</param>
    /// <param name="AnimationTask">
    /// A task that completes when the animation of the element has finished.
    /// Null if the element is not animated.
    /// </param>
    record CanvasChildrenChange(CanvasOperation Operation, Shape Element, Task? AnimationTask = null);
}
