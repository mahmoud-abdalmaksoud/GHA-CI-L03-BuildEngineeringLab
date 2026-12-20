using Xunit;
using Catalog.Domain.Entities;
namespace Catalog.Tests;
public class TicketTests
{
    [Fact] public void NegativePriceIsRejected() => Assert.Throws<ArgumentException>(() => new Ticket(1, "Event", -1m, 1));
    [Fact] public void ValidTicketRetainsPrice() => Assert.Equal(20m, new Ticket(1, "Event", 20m, 1).Price);
}
