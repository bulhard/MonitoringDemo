using Microsoft.AspNetCore.Mvc;
using Monitoring.Node.Stores;

namespace Monitoring.Node.Controllers;

[ApiController]
[Route("api/status")]
public class StatusController : ControllerBase
{
    private readonly INodeStateStore _store;

    public StatusController(INodeStateStore store)
    {
        _store = store;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_store.GetAll());
    }

    [HttpGet("{nodeId}")]
    public IActionResult Get(string nodeId)
    {
        var node = _store.Get(nodeId);

        if (node is null)
        {
            return NotFound();
        }

        return Ok(node);
    }
}