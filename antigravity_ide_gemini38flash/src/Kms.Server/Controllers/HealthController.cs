using Kms.Server.Data;
using Kms.Shared.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Kms.Server.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    private readonly KmsDbContext _context;
    private readonly ILogger<HealthController> _logger;

    public HealthController(KmsDbContext context, ILogger<HealthController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> CheckHealth()
    {
        try
        {
            var canConnect = await _context.Database.CanConnectAsync();
            var groupCount = canConnect ? await _context.SysCodeGroups.CountAsync() : 0;
            var detailCount = canConnect ? await _context.SysCodeDetails.CountAsync() : 0;
            var articleCount = canConnect ? await _context.KmsArticles.CountAsync() : 0;

            return Ok(new
            {
                Status = canConnect ? "Healthy" : "Degraded",
                Database = "Oracle 21c XE",
                ConnectionSuccess = canConnect,
                GroupCount = groupCount,
                DetailCount = detailCount,
                ArticleCount = articleCount,
                ServerTime = DateTime.Now
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Health check failed");
            return StatusCode(500, new
            {
                Status = "Unhealthy",
                Database = "Oracle 21c XE",
                Error = ex.Message,
                ServerTime = DateTime.Now
            });
        }
    }
}
