
using SupportHive.Tickets.Domain.Common;

namespace SupportHive.Tickets.Domain.Tickets;

public class Ticket : AggregateRoot<string>
{
    public string TenantId { get; private set; } = string.Empty;
    public string Title { get; private set; } = default;
    public string Description { get; private set; } = default!;
    public TicketStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Ticket() { }

    public static Ticket Create(string id, string tenantId, string title, string description)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new InvalidOperationException("Ticket title cannot be empty.");

        return new Ticket()
        {
            TenantId = tenantId,
            Title = title,
            Description = description,
            Status = TicketStatus.Open,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Close()
    {
        if (Status == TicketStatus.Closed)
            throw new InvalidOperationException("Ticket is already closed.");

        Status = TicketStatus.Closed;
    }

}
