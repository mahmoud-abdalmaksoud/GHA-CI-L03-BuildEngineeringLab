namespace Catalog.Domain.Entities;
public sealed class Ticket
{
    public int Id { get; }
    public string EventName { get; }
    public decimal Price { get; }
    public int Available { get; }
    public Ticket(int id, string eventName, decimal price, int available)
    {
        if (id <= 0 || string.IsNullOrWhiteSpace(eventName) || price < 0 || available < 0)
            throw new ArgumentException("Invalid ticket data.");
        (Id, EventName, Price, Available) = (id, eventName, price, available);
    }
}
