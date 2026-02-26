using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mini_CRM.Data;

namespace Mini_CRM.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AuditLogsController : ControllerBase
	{
		private readonly AppdbContext _context;

		public AuditLogsController(AppdbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public IActionResult Get([FromQuery] int take = 50)
		{
			take = Math.Clamp(take, 1, 200);

			var logs = _context.AuditLogs
				.AsNoTracking()
				.OrderByDescending(x => x.Timestamp)
				.Take(take)
				.ToList();

			return Ok(logs);
		}
	}
}

