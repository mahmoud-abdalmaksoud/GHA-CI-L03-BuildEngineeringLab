using Catalog.Application.Services;
using Microsoft.AspNetCore.Mvc;
namespace Catalog.Api.Controllers;
[ApiController]
[Route("api/catalog")]
public sealed class CatalogController(CatalogService service) : ControllerBase
{
    [HttpGet] public IActionResult GetAll() => Ok(service.GetAll());
    [HttpGet("{id:int}")] public IActionResult Get(int id)
    {
        var ticket = service.GetById(id);
        return ticket is null ? NotFound() : Ok(ticket);
    }
}
