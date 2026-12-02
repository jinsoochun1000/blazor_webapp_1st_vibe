using Kms.Server.Data;
using Kms.Shared.Common;
using Kms.Shared.DTOs.Kms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Kms.Server.Controllers;

[ApiController]
[Route("api/kms-articles")]
[Produces("application/json")]
public class KmsArticleController : ControllerBase
{
    private readonly KmsDbContext _context;

    public KmsArticleController(KmsDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetArticles([FromQuery] string? category, [FromQuery] string? search)
    {
        var query = _context.KmsArticles.AsNoTracking().Where(a => a.UseYn == "Y").AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(a => a.CategoryCode == category);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(a => a.Title.Contains(search) || a.Content.Contains(search) || (a.Tags != null && a.Tags.Contains(search)));
        }

        var articles = await query
            .OrderByDescending(a => a.CreatedAt)
            .Take(20)
            .ToListAsync();

        // 공통코드 매핑
        var categories = await _context.SysCodeDetails
            .Where(d => d.GroupId == "KMS_CATEGORY")
            .ToDictionaryAsync(d => d.Code, d => d.CodeName);

        var docTypes = await _context.SysCodeDetails
            .Where(d => d.GroupId == "DOC_TYPE")
            .ToDictionaryAsync(d => d.Code, d => d.CodeName);

        var securityLevels = await _context.SysCodeDetails
            .Where(d => d.GroupId == "SECURITY_LEVEL")
            .ToDictionaryAsync(d => d.Code, d => d.CodeName);

        var dtos = articles.Select(a => new KmsArticleDto
        {
            ArticleId = a.ArticleId,
            Title = a.Title,
            Content = a.Content,
            CategoryCode = a.CategoryCode,
            CategoryName = categories.GetValueOrDefault(a.CategoryCode, a.CategoryCode),
            DocType = a.DocType,
            DocTypeName = docTypes.GetValueOrDefault(a.DocType, a.DocType),
            SecurityLevel = a.SecurityLevel,
            SecurityLevelName = securityLevels.GetValueOrDefault(a.SecurityLevel, a.SecurityLevel),
            Tags = a.Tags,
            ViewCount = a.ViewCount,
            UseYn = a.UseYn,
            CreatedAt = a.CreatedAt,
            CreatedBy = a.CreatedBy
        }).ToList();

        return Ok(ApiResponse<List<KmsArticleDto>>.Ok(dtos));
    }
}
