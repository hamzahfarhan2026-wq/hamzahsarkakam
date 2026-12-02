using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DatabaseController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public DatabaseController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet("status")]
        public async Task<IActionResult> GetStatus()
        {
            var connection = _db.Database.GetDbConnection();

            if (!await _db.Database.CanConnectAsync())
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    connected = false,
                    database = connection.Database,
                    server = connection.DataSource
                });
            }

            return Ok(new
            {
                connected = true,
                database = connection.Database,
                server = connection.DataSource
            });
        }
    }
}
