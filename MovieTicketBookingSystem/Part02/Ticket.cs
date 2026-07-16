using System;
using System.Collections.Generic;
using System.Text;

namespace CinemaTicketBooking.Part02;

internal class Projector
{
    public void Start() => Console.WriteLine("Projector started.");
    public void Stop() => Console.WriteLine("Projector stopped.");
}

internal class Ticket : IPrintable, IBookable, ICloneable
{
    private string _movieName;
    public string MovieName
    {
        get
        {
           return _movieName;
        }
        set
        {
            if(!String.IsNullOrEmpty(value))
                _movieName = value;
        }
    }
    private double _price;
    public double Price
    {
        get
        {
            return _price;
        }
        set
        {
            if (value > 0)
                _price = value;
        }
    }
    public TicketType TicketType { get; set; }
    public Seat Seat { get; set; }

    public double PriceAfterTax => _price * 1.14;

    private static int _ticketCounter = 0;
    public static int TicketCounter => _ticketCounter;

    public int TicketId {  get; private set; }
    public Ticket(string movieName, TicketType type, Seat seat, double price)
    {
        _ticketCounter++;
        TicketId = _ticketCounter;
        MovieName = movieName;
        TicketType = type;
        Seat = seat;
        _price = price;
    }

    public Ticket(string movieName) : this(movieName, TicketType.Standard, new Seat(), 50)
    {

    }

    // Lets StandardTicket / VIPTicket / IMAXTicket construct with (movieName, decimal price)
    public Ticket(string movieName, decimal price)
        : this(movieName, TicketType.Standard, new Seat(), (double)price)
    {
    }

    public override string ToString()
    {
        return $"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP";
    }

    // ---------- IBookable implementation (Requirement 2) ----------
    public bool IsBooked { get; private set; } = false;

    // A ticket can only be booked once.
    public bool Book()
    {
        if (IsBooked)
        {
            Console.WriteLine($"Ticket #{TicketId} is already booked. Booking failed.");
            return false;
        }
        IsBooked = true;
        return true;
    }

    // A ticket can only be cancelled if it is currently booked.
    public bool Cancel()
    {
        if (!IsBooked)
        {
            Console.WriteLine($"Ticket #{TicketId} is not booked. Cancellation failed.");
            return false;
        }
        IsBooked = false;
        return true;
    }

    public static int GetTotalTickets() => _ticketCounter;

    public double CalcTotal(double taxPercent)
    {
        return _price + (_price * taxPercent / 100);
    }
    public double ApplyDiscount(ref double discount)
    {
        if (discount > 0 && discount <= _price)
        {
            _price -= discount;
            discount = 0;
        }
        return _price;
    }

    // ---------- IPrintable implementation (Requirement 1) ----------
    // Single unified method every printable ticket shares. Derived classes
    // no longer override PrintTicket() itself; they override the
    // GetSpecificDetails() hook below to inject their own fields into the
    // common line format. This is what lets Cinema and BookingHelper print
    // ANY ticket type through the same IPrintable contract.
    public void PrintTicket()
    {
        string details = GetSpecificDetails();
        string detailsSegment = string.IsNullOrEmpty(details) ? "" : $"{details} | ";

        Console.WriteLine(
            $"[Ticket #{TicketId}] {MovieName} | {TicketType} | {detailsSegment}" +
            $"Price: {Price:0.##} | After Tax: {PriceAfterTax:0.##} | Booked: {(IsBooked ? "Yes" : "No")}");
    }

    // Template-method hook. Base has nothing extra to add, so it returns
    // an empty string; StandardTicket/VIPTicket/IMAXTicket each override
    // this to supply their own specific details (seat, lounge, 3D, etc.).
    protected virtual string GetSpecificDetails() => string.Empty;

    // ---------- ICloneable implementation (Requirement 3) ----------
    // Creates a full, independent copy of this ticket (whatever its actual
    // runtime type is — Standard, VIP or IMAX), so that changing the clone
    // afterwards never affects the original.
    public object Clone()
    {
        // MemberwiseClone() copies every field of the ACTUAL runtime type
        // (e.g. it also copies VIPTicket's LoungeAccess/ServiceFee if this
        // is a VIPTicket). All of Ticket's fields are value types or
        // immutable strings, so there is no mutable reference type shared
        // between original and clone — MemberwiseClone() already gives us
        // a fully independent (deep) copy in this design.
        Ticket clone = (Ticket)this.MemberwiseClone();

        // A clone represents a brand-new sale, so it gets its own ticket ID...
        _ticketCounter++;
        clone.TicketId = _ticketCounter;

        // ...and it has not been booked yet, regardless of the original's status.
        clone.IsBooked = false;

        return clone;
    }

    // Existing overload (different signature = overloading, not overriding)
    public void PrintTicket(double taxPercent)
    {
        Console.WriteLine($"Movie Name                 : {MovieName}");
        Console.WriteLine($"TicketType                 : {TicketType}");
        Console.WriteLine($"Seat                       : {Seat}");
        Console.WriteLine($"Price                      : {_price}");
        Console.WriteLine($"Total ({taxPercent}% tax   : {CalcTotal(taxPercent)}");
    }

    public void PrintTicketBasic()
    {
        Console.WriteLine($"Movie : {MovieName}");
        Console.WriteLine($"Type  : {TicketType}");
        Console.WriteLine($"Seat  : {Seat}");
        Console.WriteLine($"Price : {_price:F2}");
    }

    // 1.b Two overloaded versions of SetPrice
    public void SetPrice(decimal price)
    {
        if (price > 0)
            Price = (double)price;
    }

    public void SetPrice(decimal basePrice, decimal multiplier)
    {
        if (basePrice > 0 && multiplier > 0)
            Price = (double)(basePrice * multiplier);
    }

    public int GetTotalTicketsSold() => TicketCounter;
}
