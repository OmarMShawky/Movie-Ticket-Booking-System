namespace CinemaTicketBooking.Part02;

internal class Program
{
    static void Main()
    {
        // 5.a Create a Cinema and open it
        Cinema cinema = new Cinema("Downtown Cinema");
        cinema.OpenCinema();

        // 5.b Create one ticket of each type
        StandardTicket t1 = new StandardTicket("Inception", 120m, "A-5");
        VIPTicket t2 = new VIPTicket("Avengers", 200m, true);
        IMAXTicket t3 = new IMAXTicket("Dune", 180m, false);

        // 5.c Test both versions of SetPrice on one ticket
        Console.WriteLine("========== Testing SetPrice ==========");
        t1.SetPrice(150m);              // sets price directly
        Console.WriteLine($"After SetPrice(150): {t1.Price:F2} EGP");

        t1.SetPrice(100m, 1.2m);        // sets price = base * multiplier = 120
        Console.WriteLine($"After SetPrice(100, 1.2): {t1.Price:F2} EGP");

        // 5.d Add all tickets to the Cinema and print them
        cinema.AddTicket(t1);
        cinema.AddTicket(t2);
        cinema.AddTicket(t3);

        Console.WriteLine();
        cinema.PrintAllTickets();

        // 5.e Call ProcessTicket() with one of the tickets
        Console.WriteLine();
        Cinema.ProcessTicket(t2);

        // Statistics
        Console.WriteLine("\n========== Statistics ==========");
        Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTickets()}");
        Console.WriteLine(BookingHelper.GenerateBookingReference());
        Console.WriteLine(BookingHelper.GenerateBookingReference());

        // 5.f Close Cinema
        Console.WriteLine();
        cinema.CloseCinema();
    }
}
