using AppKit;
using Microsoft.Maui.Platforms.MacOS.Handlers;

namespace MauiGallery;

// TODO(maui-bug): the AppKit backend's DatePicker and TimePicker handlers (dotnet/maui-labs, platforms/MacOS) measure the
// NSDatePicker by its intrinsic size, which AppKit doesn't update when the shown elements or value change, and never
// ask MAUI to measure again, so the TimePicker's "09:30" was cut off at "09:3". These measure the picker's cell, which
// sizes itself to what it shows, and re-measure when the format or value changes. Remove them once the backend does.
internal sealed class MeasuredDatePickerHandler : DatePickerHandler
{
    public override Size GetDesiredSize(double widthConstraint, double heightConstraint) =>
        MeasuredDatePickers.Measure(PlatformView, base.GetDesiredSize(widthConstraint, heightConstraint), VirtualView);
}

internal sealed class MeasuredTimePickerHandler : TimePickerHandler
{
    public override Size GetDesiredSize(double widthConstraint, double heightConstraint) =>
        MeasuredDatePickers.Measure(PlatformView, base.GetDesiredSize(widthConstraint, heightConstraint), VirtualView);
}

internal static class MeasuredDatePickers
{
    public static MauiAppBuilder UseMeasuredDatePickers(this MauiAppBuilder builder)
    {
        foreach (var key in new[] { nameof(IDatePicker.Format), nameof(IDatePicker.Date) })
        {
            DatePickerHandler.Mapper.AppendToMapping(key, (handler, view) => Remeasure(handler.PlatformView, view));
        }

        foreach (var key in new[] { nameof(ITimePicker.Format), nameof(ITimePicker.Time) })
        {
            TimePickerHandler.Mapper.AppendToMapping(key, (handler, view) => Remeasure(handler.PlatformView, view));
        }

        return builder.ConfigureMauiHandlers(handlers =>
        {
            handlers.AddHandler<DatePicker, MeasuredDatePickerHandler>();
            handlers.AddHandler<TimePicker, MeasuredTimePickerHandler>();
        });
    }

    public static Size Measure(NSDatePicker? picker, Size measured, IView? view)
    {
        if (picker?.Cell is not { } cell || view is null)
        {
            return measured;
        }

        var fitting = cell.CellSize;
        var width = view.Width >= 0 && double.IsFinite(view.Width) ? measured.Width : Math.Max(measured.Width, Math.Ceiling((double)fitting.Width));
        var height = view.Height >= 0 && double.IsFinite(view.Height) ? measured.Height : Math.Max(measured.Height, Math.Ceiling((double)fitting.Height));
        return new Size(width, height);
    }

    private static void Remeasure(NSDatePicker picker, IView view)
    {
        picker.InvalidateIntrinsicContentSize();
        view.InvalidateMeasure();
    }
}
