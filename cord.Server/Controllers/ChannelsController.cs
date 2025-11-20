using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using cord.Server.Data;
using cord.Server.Models;

namespace cord.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChannelsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public ChannelsController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _db.Channels.Select(c => new { c.Id, c.Name, c.IsPrivate }).ToListAsync());

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Channel channel)
        {
            _db.Channels.Add(channel);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new { id = channel.Id }, channel);
        }
    }
}