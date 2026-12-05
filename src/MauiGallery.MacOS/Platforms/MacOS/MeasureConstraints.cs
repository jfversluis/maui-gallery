using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

// TODO(maui-bug): the AppKit backend's handlers (dotnet/maui-labs, platforms/MacOS) measure a view against the space its
// parent offers and only then clamp the result to WidthRequest and MaximumWidthRequest. A label that should wrap within
// them stayed on one line and was cut off, and a layout measured its children too wide: a wrapping FlexLayout inside a
// VerticalStackLayout with a WidthRequest measured one row but arranged three, so its last rows were cut off, and a chat
// bubble's text didn't wrap within the bubble's MaximumWidthRequest. Like .NET MAUI's iOS backend, these handlers narrow
// the constraints first. Remove them once the backend does.
internal static class MeasureConstraints
{
    /// <summary>Whether a .NET MAUI layout around this view measures it, so its own layout pass needn't.</summary>
    public static bool IsMeasuredByParent(AppKit.NSView view) => view.Superview is
        Microsoft.Maui.Platforms.MacOS.Platform.MacOSContainerView { CrossPlatformMeasure: not null } or
        BorderNSView { CrossPlatformMeasure: not null } ||
        // A ScrollView's content: the backend's ScrollView handler measures and arranges it (its document view's type
        // is internal).
        view.Superview?.GetType().Name == "FlippedDocumentView";

    public static double Width(IView view, double constraint) => Narrow(constraint, view.Width, view.MaximumWidth);

    public static double Height(IView view, double constraint) => Narrow(constraint, view.Height, view.MaximumHeight);

    private static double Narrow(double constraint, double request, double maximum)
    {
        if (request >= 0 && double.IsFinite(request))
        {
            constraint = Math.Min(constraint, request);
        }

        return maximum >= 0 && double.IsFinite(maximum) ? Math.Min(constraint, maximum) : constraint;
    }
}

/// <summary>A layout's view that leaves measuring to the .NET MAUI layout around it, as on .NET MAUI's other backends.</summary>
// TODO(maui-bug): the AppKit backend's container views (dotnet/maui-labs, platforms/MacOS) measure their layout again in
// every native layout pass, against the size they were just arranged at. A layout inside another one has already been
// measured by its parent, and measuring it against its final size can squeeze it: a FlexLayout takes each item's margin
// off that height twice, so the gallery's chips were measured 4 points too short and cut off the bottom of their text.
// .NET MAUI's iOS backend only measures a layout in its native layout pass when no .NET MAUI layout contains it
// (IsFinalMeasureHandledBySuperView); this does the same. Remove it once the backend does.
[MauiGallery.DesignSystem.Components.PlatformViewWrapper]
internal sealed class ParentMeasuredContainerView : Microsoft.Maui.Platforms.MacOS.Platform.MacOSContainerView
{
    /// <summary>Set when the layout around this one measures it; its next layout pass then needn't.</summary>
    public bool MeasuredSinceLayout { get; set; }

    public override void Layout()
    {
        // AppKit can also lay out a view whose own content changed without laying out the layout around it first: it
        // measures itself then, as the backend does.
        var skip = MeasuredSinceLayout && MeasureConstraints.IsMeasuredByParent(this);
        MeasuredSinceLayout = false;
        if (!skip || CrossPlatformMeasure is not { } measure)
        {
            base.Layout();
            return;
        }

        CrossPlatformMeasure = null;
        try
        {
            base.Layout();
        }
        finally
        {
            CrossPlatformMeasure = measure;
        }
    }
}

/// <summary>The backend's Layout handler, measuring children within the layout's own size requests.</summary>
internal sealed class ConstrainedLayoutHandler : LayoutHandler
{
    protected override Microsoft.Maui.Platforms.MacOS.Platform.MacOSContainerView CreatePlatformView() => new ParentMeasuredContainerView();

    protected override void ConnectHandler(Microsoft.Maui.Platforms.MacOS.Platform.MacOSContainerView platformView)
    {
        base.ConnectHandler(platformView);
        platformView.CrossPlatformArrange = ViewPlacement.FollowArrange(platformView.CrossPlatformArrange,
            () => (this as IViewHandler).VirtualView as IEnumerable<IView> ?? []);
    }

    public override Size GetDesiredSize(double widthConstraint, double heightConstraint)
    {
        if (PlatformView is ParentMeasuredContainerView container)
        {
            container.MeasuredSinceLayout = true;
        }

        return VirtualView is { } view
            ? base.GetDesiredSize(MeasureConstraints.Width(view, widthConstraint), MeasureConstraints.Height(view, heightConstraint))
            : base.GetDesiredSize(widthConstraint, heightConstraint);
    }
}

/// <summary>The backend's ContentView handler, measuring its content within the view's own size requests.</summary>
internal sealed class ConstrainedContentViewHandler : ContentViewHandler
{
    protected override Microsoft.Maui.Platforms.MacOS.Platform.MacOSContainerView CreatePlatformView() => new ParentMeasuredContainerView();

    protected override void ConnectHandler(Microsoft.Maui.Platforms.MacOS.Platform.MacOSContainerView platformView)
    {
        base.ConnectHandler(platformView);
        platformView.CrossPlatformArrange = ViewPlacement.FollowArrange(platformView.CrossPlatformArrange,
            () => (this as IViewHandler).VirtualView is IContentView { PresentedContent: IView content } ? [content] : []);
    }

    public override Size GetDesiredSize(double widthConstraint, double heightConstraint)
    {
        if (PlatformView is ParentMeasuredContainerView container)
        {
            container.MeasuredSinceLayout = true;
        }

        return VirtualView is { } view
            ? base.GetDesiredSize(MeasureConstraints.Width(view, widthConstraint), MeasureConstraints.Height(view, heightConstraint))
            : base.GetDesiredSize(widthConstraint, heightConstraint);
    }
}

/// <summary>The backend's Label handler, measuring the text within the label's own size requests.</summary>
internal sealed class ConstrainedLabelHandler : LabelHandler
{
    private bool? _wasRightToLeft;

    public static MauiAppBuilder Register(MauiAppBuilder builder) =>
        builder.ConfigureMauiHandlers(handlers => handlers.AddHandler<Label, ConstrainedLabelHandler>());

    protected override Microsoft.Maui.Platforms.MacOS.Platform.MauiNSTextField CreatePlatformView() =>
        new VerticallyAlignedTextField();

    public override Size GetDesiredSize(double widthConstraint, double heightConstraint) => VirtualView is { } label
        ? base.GetDesiredSize(MeasureConstraints.Width(label, widthConstraint), MeasureConstraints.Height(label, heightConstraint))
        : base.GetDesiredSize(widthConstraint, heightConstraint);

    public override void PlatformArrange(Rect rect)
    {
        base.PlatformArrange(rect);
        ViewPlacement.FollowDirection(this, ref _wasRightToLeft);
    }
}

internal static class ConstrainedLabels
{
    public static MauiAppBuilder UseConstrainedLabels(this MauiAppBuilder builder)
    {
        foreach (var key in ViewPlacement.LabelTextKeys.Append(nameof(Label.MaxLines)))
        {
            LabelHandler.Mapper.AppendToMapping(key, TruncateLastLine);
        }

        return ConstrainedLabelHandler.Register(builder).ConfigureMauiHandlers(handlers =>
        {
            handlers.AddHandler<Layout, ConstrainedLayoutHandler>();
            handlers.AddHandler<ContentView, ConstrainedContentViewHandler>();
            handlers.AddHandler<ContentPresenter, ConstrainedContentViewHandler>();
        });
    }

    // TODO(maui-bug): the AppKit backend's LabelHandler maps TailTruncation to a truncating NSLineBreakMode, which
    // AppKit always draws on one line, so MaxLines="2" with TailTruncation showed a single line. AppKit wraps and
    // truncates only the last visible line when the text wraps by word and TruncatesLastVisibleLine is set. Like the
    // other platforms, a truncating label without MaxLines stays on one line. The line break mode is set again whenever
    // the backend rebuilds the text, and put back when the label stops truncating over several lines. Remove this once
    // the backend does it.
    private static void TruncateLastLine(LabelHandler handler, ILabel label)
    {
        if (label is not Label mauiLabel || handler.PlatformView is not { } field)
        {
            return;
        }

        var overLines = mauiLabel is { LineBreakMode: LineBreakMode.TailTruncation, MaxLines: > 1 };
        var mode = overLines ? AppKit.NSLineBreakMode.ByWordWrapping : mauiLabel.LineBreakMode switch
        {
            LineBreakMode.NoWrap => AppKit.NSLineBreakMode.Clipping,
            LineBreakMode.CharacterWrap => AppKit.NSLineBreakMode.CharWrapping,
            LineBreakMode.HeadTruncation => AppKit.NSLineBreakMode.TruncatingHead,
            LineBreakMode.TailTruncation => AppKit.NSLineBreakMode.TruncatingTail,
            LineBreakMode.MiddleTruncation => AppKit.NSLineBreakMode.TruncatingMiddle,
            _ => AppKit.NSLineBreakMode.ByWordWrapping,
        };
        var wraps = mode is AppKit.NSLineBreakMode.ByWordWrapping or AppKit.NSLineBreakMode.CharWrapping;
        field.LineBreakMode = mode;
        if (field.Cell is { } cell)
        {
            cell.Wraps = wraps;
            cell.TruncatesLastVisibleLine = overLines;
        }

        // A label that truncates or clips without MaxLines stays on one line.
        field.MaximumNumberOfLines = mauiLabel.MaxLines > 0 ? mauiLabel.MaxLines : wraps ? 0 : 1;

        ViewPlacement.RewriteParagraphs(field, style => style.LineBreakMode = mode);
        field.InvalidateIntrinsicContentSize();
    }
}
