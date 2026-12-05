using AppKit;
using Microsoft.Maui.Platforms.MacOS.Handlers;
using Microsoft.Maui.Platforms.MacOS.Platform;

namespace MauiGallery;

/// <summary>The backend's IndicatorView handler, showing an IndicatorTemplate when there is one.</summary>
// TODO(maui-bug): the AppKit backend's IndicatorViewHandler (dotnet/maui-labs, platforms/MacOS) always draws plain
// dots and ignores IndicatorTemplate, so a template whose Selected state widens the current indicator into a pill
// (IndicatorView's "Design your own indicators") showed the platform dots. Like .NET MAUI's iOS backend, this shows the
// IndicatorView's own layout of templated indicators instead, which moves the current one to the Selected state.
// Remove this once the backend supports IndicatorTemplate.
internal sealed class TemplatedIndicatorViewHandler : IndicatorViewHandler
{
    private NSView? _templated;
    private IView? _templatedLayout;

    public static MauiAppBuilder Register(MauiAppBuilder builder)
    {
        foreach (var key in new[]
        {
            nameof(IndicatorView.Count), nameof(IndicatorView.Position), nameof(IndicatorView.IndicatorColor),
            nameof(IndicatorView.SelectedIndicatorColor), nameof(IndicatorView.IndicatorSize),
            nameof(IndicatorView.IndicatorsShape), nameof(IndicatorView.IndicatorTemplate),
        })
        {
            Mapper.AppendToMapping(key, (handler, _) => (handler as TemplatedIndicatorViewHandler)?.UpdateTemplate());
        }

        return builder.ConfigureMauiHandlers(handlers => handlers.AddHandler<IndicatorView, TemplatedIndicatorViewHandler>());
    }

    private IView? TemplatedLayout => (this as IViewHandler).VirtualView is IndicatorView { IndicatorTemplate: not null } view
        ? (view as ITemplatedIndicatorView).IndicatorsLayoutOverride
        : null;

    public override Size GetDesiredSize(double widthConstraint, double heightConstraint) =>
        TemplatedLayout is { } layout
            ? layout.Measure(widthConstraint, heightConstraint)
            : base.GetDesiredSize(widthConstraint, heightConstraint);

    public override void PlatformArrange(Rect rect)
    {
        base.PlatformArrange(rect);
        if (TemplatedLayout is { } layout)
        {
            var size = layout.Measure(rect.Width, rect.Height);
            layout.Arrange(new Rect((rect.Width - size.Width) / 2, (rect.Height - size.Height) / 2, size.Width, size.Height));
        }
    }

    private void UpdateTemplate()
    {
        if ((this as IViewHandler).PlatformView is not NSView container || MauiContext is null)
        {
            return;
        }

        var layout = TemplatedLayout;
        if (layout is null || layout != _templatedLayout)
        {
            // No template any more, or a new one: IndicatorView makes a new layout for it.
            var hadTemplate = _templated is not null;
            _templated?.RemoveFromSuperview();
            _templated = null;
            _templatedLayout = null;

            if (layout is null && hadTemplate && (this as IViewHandler).VirtualView is IndicatorView view)
            {
                // Back to the backend's own dots, which were removed for the template.
                MapIndicators(this, view);
                view.InvalidateMeasure();
            }
        }

        if (layout is null)
        {
            return;
        }

        // The backend adds its dots again whenever an indicator property changes.
        foreach (var dot in container.Subviews.Where(view => view != _templated).ToArray())
        {
            dot.RemoveFromSuperview();
        }

        if (_templated is null)
        {
            _templated = layout.ToMacOSPlatform(MauiContext);
            _templatedLayout = layout;
            container.AddSubview(_templated);
        }

        (this as IViewHandler).VirtualView?.InvalidateMeasure();
    }
}
