using Xunit;
using Catalog.Application.Services;
namespace Catalog.Tests;
public class CatalogServiceTests
{
    [Fact] public void CatalogContainsTwoTickets() => Assert.Equal(2, new CatalogService().GetAll().Count);
    [Fact] public void AvailableTicketReturnsTrue() => Assert.True(new CatalogService().IsAvailable(1));
    [Fact] public void SoldOutTicketReturnsFalse() => Assert.False(new CatalogService().IsAvailable(2));
    [Fact] public void MissingTicketReturnsNull() => Assert.Null(new CatalogService().GetById(999));
}
