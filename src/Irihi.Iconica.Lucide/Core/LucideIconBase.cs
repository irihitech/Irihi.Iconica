using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;

namespace Irihi.Iconica.Lucide;

public abstract class LucideIconBase : Control
{
    public static readonly StyledProperty<IBrush?> StrokeProperty =
        TextElement.ForegroundProperty.AddOwner<LucideIconBase>();

    public static readonly StyledProperty<double> StrokeWidthProperty =
        AvaloniaProperty.Register<LucideIconBase, double>(nameof(StrokeWidth), 2);

    public static readonly StyledProperty<PenLineCap> LineCapProperty =
        AvaloniaProperty.Register<LucideIconBase, PenLineCap>(nameof(LineCap), PenLineCap.Round);

    public static readonly StyledProperty<PenLineJoin> LineJoinProperty =
        AvaloniaProperty.Register<LucideIconBase, PenLineJoin>(nameof(LineJoin), PenLineJoin.Round);

    static LucideIconBase()
    {
        WidthProperty.OverrideDefaultValue<LucideIconBase>(24);
        HeightProperty.OverrideDefaultValue<LucideIconBase>(24);
        AffectsRender<LucideIconBase>(StrokeProperty, StrokeWidthProperty, LineCapProperty, LineJoinProperty);
    }

    public IBrush? Stroke
    {
        get => GetValue(StrokeProperty);
        set => SetValue(StrokeProperty, value);
    }

    public double StrokeWidth
    {
        get => GetValue(StrokeWidthProperty);
        set => SetValue(StrokeWidthProperty, value);
    }

    public PenLineCap LineCap
    {
        get => GetValue(LineCapProperty);
        set => SetValue(LineCapProperty, value);
    }

    public PenLineJoin LineJoin
    {
        get => GetValue(LineJoinProperty);
        set => SetValue(LineJoinProperty, value);
    }

    protected abstract DrawingElement[] DrawingData { get; }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (Stroke is not { } brush) return;
        var pen = new Pen(brush, StrokeWidth, lineCap: LineCap, lineJoin: LineJoin);
        using (context.PushTransform(Matrix.CreateScale(Bounds.Width / 24, Bounds.Height / 24)))
        {
            foreach (var element in DrawingData)
            {
                var fill = element.FillIndex == 0 ? brush : null;
                switch (element)
                {
                    case PathDrawingElement path:
                        context.DrawPathElement(path, fill, pen);
                        break;
                    case EllipseDrawingElement ellipse:
                        context.DrawEllipseElement(ellipse, fill, pen);
                        break;
                    case RectDrawingElement rect:
                        context.DrawRectElement(rect, fill, pen);
                        break;
                    case LineDrawingElement line:
                        context.DrawLineElement(line, pen);
                        break;
                }
            }
        }
    }
}
