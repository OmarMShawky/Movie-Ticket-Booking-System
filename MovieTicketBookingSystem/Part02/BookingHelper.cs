namespace CinemaTicketBooking.Part02;

static class BookingHelper
{
    private static int _bookingCounter = 0;
    public static string GenerateBookingReference()
    {
        _bookingCounter++;
        return $"BK-{_bookingCounter}";
    }

    public static void PrintAll(IPrintable[] items)
    {
        if (items == null) return;

        foreach (IPrintable item in items)
        {
            item?.PrintTicket();
        }
    }
}