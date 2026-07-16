namespace CinemaTicketBooking.Part02;

internal class Program
{
    static void Main()
    {
        // a. Create a Cinema and open it
        Cinema cinema = new Cinema("Downtown Cinema");
        cinema.OpenCinema();

        // b. Create one of each ticket type with hardcoded data
        StandardTicket t1 = new StandardTicket("Inception", 80m, "A5");
        VIPTicket t2 = new VIPTicket("Avengers", 200m, true);
        IMAXTicket t3 = new IMAXTicket("Dune", 100m, true); // +30 EGP for 3D

        t1.Book();
        t2.Book();
        t3.Book();

        cinema.AddTicket(t1);
        cinema.AddTicket(t2);
        cinema.AddTicket(t3);

        Console.WriteLine();
        Console.WriteLine("--- Booking Rule Check ---");
        bool rebooked = t1.Book();
        Console.WriteLine($"Trying to book Ticket #{t1.TicketId} again succeeded? {rebooked}");

        // c. Print all tickets through the Cinema
        Console.WriteLine();
        cinema.PrintAllTickets();

        // d. Clone a VIP ticket, change the clone's movie name
        Console.WriteLine();
        Console.WriteLine("--- Clone Test ---");
        VIPTicket t2Clone = (VIPTicket)t2.Clone();
        t2Clone.MovieName = "Interstellar";

        Console.Write("Original : ");
        t2.PrintTicket();
        Console.Write("Clone    : ");
        t2Clone.PrintTicket();

        // e. Cancel one ticket and reprint it to show the updated status.
        Console.WriteLine();
        Console.WriteLine("--- After Cancellation ---");
        t1.Cancel();
        t1.PrintTicket();

        bool recancelled = t1.Cancel();
        Console.WriteLine($"Trying to cancel Ticket #{t1.TicketId} again succeeded? {recancelled}");

        // f. Use the utility method to print an array of printable tickets
        Console.WriteLine();
        Console.WriteLine("--- BookingHelper.PrintAll ---");
        IPrintable[] printableTickets = { t1, t2, t3 };
        BookingHelper.PrintAll(printableTickets);

        // g. Close the Cinema.
        Console.WriteLine();
        cinema.CloseCinema();
    }
}
