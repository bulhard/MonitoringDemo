using Microsoft.AspNetCore.Mvc;
using Monitoring.Contracts.Models;
using Monitoring.Node.Stores;

namespace Monitoring.Node.Controllers
{
    [ApiController]
    [Route("api/seeder")]
    public class DataSeederController : ControllerBase
    {
        private readonly INodeStateStore _store;

        public DataSeederController(INodeStateStore store)
        {
            this._store = store;
        }

        [HttpGet("seed")]
        public IActionResult Seed()
        {
            var nodes = new[]
            {
            new NodeState
                {
                    NodeId = "NODE-A",
                    Temperature = 22.5,
                    Humidity = 45,
                    HasPower = true,
                    LastUpdateUtc = DateTime.UtcNow
                },
                new NodeState
                {
                    NodeId = "NODE-B",
                    Temperature = 27.8,
                    Humidity = 63,
                    HasPower = true,
                    LastUpdateUtc = DateTime.UtcNow
                },
                new NodeState
                {
                    NodeId = "NODE-C",
                    Temperature = 31.2,
                    Humidity = 78,
                    HasPower = false,
                    LastUpdateUtc = DateTime.UtcNow
                }
            };

            foreach (var node in nodes)
            {
                _store.Update(node);
            }

            return Ok(nodes);
        }

        [HttpGet("randomize/{nodeId}")]
        public IActionResult Randomize(string nodeId)
        {
            var node = _store.Get(nodeId);

            if (node is null)
            {
                return NotFound();
            }

            var updated = new NodeState
            {
                NodeId = nodeId,
                Temperature = Random.Shared.Next(20, 40),
                Humidity = Random.Shared.Next(20, 90),
                HasPower = Random.Shared.Next(0, 2) == 1,
                LastUpdateUtc = DateTime.UtcNow
            };

            _store.Update(updated);

            return Ok(updated);
        }
    }
}