namespace CinemaTicketBooking.Part02;

interface IBookable
{
    bool IsBooked { get; }
    bool Book();
    bool Cancel();
}
