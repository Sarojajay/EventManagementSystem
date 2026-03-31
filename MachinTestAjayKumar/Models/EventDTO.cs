public class EventDTO
{
    public string EventName { get; set; }
    public string EventDescription { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Organizer { get; set; }
    public List<TicketDTO> Tickets { get; set; } = new List<TicketDTO>();
}

public class TicketDTO
{
    public string TicketNo { get; set; }
    public decimal Price { get; set; }
}