using Microsoft.AspNetCore.Mvc;
using Kms.Server.Services;
using Kms.Shared.Models;

namespace Kms.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
[Route("api/kms")]
public class KmsDocController : ControllerBase
{
    private readonly IKmsDocService _docService;
    private readonly ILogger<KmsDocController> _logger;

    public KmsDocController(IKmsDocService docService, ILogger<KmsDocController> logger)
    {
        _docService = docService;
        _logger = logger;
    }

    [HttpGet("documents")]
    public async Task<ActionResult<ApiResponse<List<KmsDocSummaryDto>>>> GetDocuments([FromQuery] long? catId, [FromQuery] string? docTypeCd, [FromQuery] string? search, CancellationToken cancellationToken)
    {
        var docs = await _docService.GetDocumentsAsync(catId, docTypeCd, search, cancellationToken);
        return Ok(ApiResponse<List<KmsDocSummaryDto>>.Ok(docs, totalCount: docs.Count));
    }

    [HttpGet("documents/{id}")]
    public async Task<ActionResult<ApiResponse<KmsDocDetailDto>>> GetDocument(long id, CancellationToken cancellationToken)
    {
        var doc = await _docService.GetDocumentByIdAsync(id, cancellationToken);
        if (doc == null)
        {
            return NotFound(ApiResponse<KmsDocDetailDto>.Fail($"지식 문서 #{id}를 찾을 수 없습니다."));
        }
        return Ok(ApiResponse<KmsDocDetailDto>.Ok(doc));
    }

    [HttpGet("categories")]
    public async Task<ActionResult<ApiResponse<List<KmsCategoryDto>>>> GetCategories(CancellationToken cancellationToken)
    {
        var cats = await _docService.GetCategoriesAsync(cancellationToken);
        return Ok(ApiResponse<List<KmsCategoryDto>>.Ok(cats, totalCount: cats.Count));
    }
}
