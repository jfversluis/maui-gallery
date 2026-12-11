using Microsoft.Maui.Platform.Impeller.Controls;
using Microsoft.Maui.Platform.Impeller.Handlers;

namespace MauiGallery.Features.NativePower;

// ImpellerCalendarView, the Impeller backend's own month calendar, drawn like every other control. ImpellerViewHandler
// is the backend's base handler, which measures the drawn view and places it in the MAUI layout.
public sealed partial class NativeCalendarHandler : ImpellerViewHandler<NativeCalendar, ImpellerCalendarView>
{
    protected override ImpellerCalendarView CreatePlatformView() => new();

    protected override void ConnectHandler(ImpellerCalendarView platformView)
    {
        base.ConnectHandler(platformView);
        platformView.DateSelected += OnDateSelected;
    }

    protected override void DisconnectHandler(ImpellerCalendarView platformView)
    {
        platformView.DateSelected -= OnDateSelected;
        base.DisconnectHandler(platformView);
    }

    private static void MapSelectedDate(NativeCalendarHandler handler, NativeCalendar calendar) =>
        handler.PlatformView.SelectedDate = calendar.SelectedDate;

    private static void MapDateRange(NativeCalendarHandler handler, NativeCalendar calendar)
    {
        handler.PlatformView.MinimumDate = calendar.MinimumDate ?? EarliestDate;
        handler.PlatformView.MaximumDate = calendar.MaximumDate ?? LatestDate;
    }

    // The drawn calendar pages to the date's month at once.
    private static void MapAnimateTo(NativeCalendarHandler handler, NativeCalendar calendar, object? args)
    {
        if (args is DateTime date)
        {
            calendar.SelectedDate = date;
            handler.PlatformView.ShowMonth(date);
        }
    }

    private void OnDateSelected(object? sender, DateTime date)
    {
        if (VirtualView is not { } calendar)
        {
            return;
        }

        calendar.SelectedDate = date;
        // A day outside the range that SelectedDate coerced back runs no mapping: show the selection again.
        PlatformView.SelectedDate = calendar.SelectedDate;
    }
}
