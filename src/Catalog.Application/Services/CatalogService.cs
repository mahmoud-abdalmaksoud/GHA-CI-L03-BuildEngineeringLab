using Catalog.Domain.Entities;
namespace Catalog.Application.Services;
public sealed class CatalogService
{
    private readonly Ticket[] tickets = [new(1, "Engineering Summit", 120m, 20), new(2, "Cloud Workshop", 80m, 0)];
    public IReadOnlyList<Ticket> GetAll() => Array.AsReadOnly(tickets);
    public Ticket? GetById(int id) => tickets.FirstOrDefault(t => t.Id == id);
    public bool IsAvailable(int id) => GetById(id) is { Available: > 0 };
}
