using Microsoft.AspNetCore.Mvc;
using Kms.Server.Services;
using Kms.Shared.Models;

namespace Kms.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommonCodeController : ControllerBase
{
    private readonly ICommonCodeService _codeService;
    private readonly ILogger<CommonCodeController> _logger;

    public CommonCodeController(ICommonCodeService codeService, ILogger<CommonCodeController> logger)
    {
        _codeService = codeService;
        _logger = logger;
    }

    // ==========================================
    // Code Groups (/api/commoncode/groups)
    // ==========================================

    [HttpGet("groups")]
    public async Task<ActionResult<ApiResponse<List<CommonGroupDto>>>> GetGroups([FromQuery] string? search, CancellationToken cancellationToken)
    {
        var groups = await _codeService.GetGroupsAsync(search, cancellationToken);
        return Ok(ApiResponse<List<CommonGroupDto>>.Ok(groups, totalCount: groups.Count));
    }

    [HttpGet("groups/{grpCd}")]
    public async Task<ActionResult<ApiResponse<CommonGroupDto>>> GetGroupByCode(string grpCd, CancellationToken cancellationToken)
    {
        var group = await _codeService.GetGroupByCodeAsync(grpCd, cancellationToken);
        if (group == null)
        {
            return NotFound(ApiResponse<CommonGroupDto>.Fail($"그룹 코드 '{grpCd}'를 찾을 수 없습니다."));
        }
        return Ok(ApiResponse<CommonGroupDto>.Ok(group));
    }

    [HttpPost("groups")]
    public async Task<ActionResult<ApiResponse<CommonGroupDto>>> CreateGroup([FromBody] CreateCommonGroupDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<CommonGroupDto>.Fail("입력 데이터를 확인하세요."));
        }

        try
        {
            var created = await _codeService.CreateGroupAsync(dto, "ADMIN", cancellationToken);
            return CreatedAtAction(nameof(GetGroupByCode), new { grpCd = created.GrpCd }, ApiResponse<CommonGroupDto>.Ok(created, "그룹 코드가 성공적으로 생성되었습니다."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<CommonGroupDto>.Fail(ex.Message));
        }
    }

    [HttpPut("groups/{grpCd}")]
    public async Task<ActionResult<ApiResponse<CommonGroupDto>>> UpdateGroup(string grpCd, [FromBody] UpdateCommonGroupDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<CommonGroupDto>.Fail("입력 데이터를 확인하세요."));
        }

        try
        {
            var updated = await _codeService.UpdateGroupAsync(grpCd, dto, "ADMIN", cancellationToken);
            return Ok(ApiResponse<CommonGroupDto>.Ok(updated, "그룹 코드가 수정되었습니다."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<CommonGroupDto>.Fail(ex.Message));
        }
    }

    [HttpDelete("groups/{grpCd}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteGroup(string grpCd, CancellationToken cancellationToken)
    {
        var success = await _codeService.DeleteGroupAsync(grpCd, cancellationToken);
        if (!success)
        {
            return NotFound(ApiResponse<bool>.Fail($"삭제할 그룹 코드 '{grpCd}'를 찾을 수 없습니다."));
        }
        return Ok(ApiResponse<bool>.Ok(true, "그룹 코드 및 하위 상세 코드가 삭제되었습니다."));
    }

    // ==========================================
    // Detailed Codes (/api/commoncode/codes)
    // ==========================================

    [HttpGet("codes")]
    public async Task<ActionResult<ApiResponse<List<CommonCodeDto>>>> GetAllCodes([FromQuery] string? search, CancellationToken cancellationToken)
    {
        var codes = await _codeService.GetAllCodesAsync(search, cancellationToken);
        return Ok(ApiResponse<List<CommonCodeDto>>.Ok(codes, totalCount: codes.Count));
    }

    [HttpGet("codes/{grpCd}")]
    public async Task<ActionResult<ApiResponse<List<CommonCodeDto>>>> GetCodesByGroup(string grpCd, [FromQuery] string? search, CancellationToken cancellationToken)
    {
        var codes = await _codeService.GetCodesByGroupAsync(grpCd, search, cancellationToken);
        return Ok(ApiResponse<List<CommonCodeDto>>.Ok(codes, totalCount: codes.Count));
    }

    [HttpGet("codes/{grpCd}/{cdId}")]
    public async Task<ActionResult<ApiResponse<CommonCodeDto>>> GetCode(string grpCd, string cdId, CancellationToken cancellationToken)
    {
        var code = await _codeService.GetCodeAsync(grpCd, cdId, cancellationToken);
        if (code == null)
        {
            return NotFound(ApiResponse<CommonCodeDto>.Fail($"코드 '{grpCd} / {cdId}'를 찾을 수 없습니다."));
        }
        return Ok(ApiResponse<CommonCodeDto>.Ok(code));
    }

    [HttpPost("codes")]
    public async Task<ActionResult<ApiResponse<CommonCodeDto>>> CreateCode([FromBody] CreateCommonCodeDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<CommonCodeDto>.Fail("입력 데이터를 확인하세요."));
        }

        try
        {
            var created = await _codeService.CreateCodeAsync(dto, "ADMIN", cancellationToken);
            return CreatedAtAction(nameof(GetCode), new { grpCd = created.GrpCd, cdId = created.CdId }, ApiResponse<CommonCodeDto>.Ok(created, "상세 코드가 성공적으로 생성되었습니다."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<CommonCodeDto>.Fail(ex.Message));
        }
    }

    [HttpPut("codes/{grpCd}/{cdId}")]
    public async Task<ActionResult<ApiResponse<CommonCodeDto>>> UpdateCode(string grpCd, string cdId, [FromBody] UpdateCommonCodeDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<CommonCodeDto>.Fail("입력 데이터를 확인하세요."));
        }

        try
        {
            var updated = await _codeService.UpdateCodeAsync(grpCd, cdId, dto, "ADMIN", cancellationToken);
            return Ok(ApiResponse<CommonCodeDto>.Ok(updated, "상세 코드가 수정되었습니다."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<CommonCodeDto>.Fail(ex.Message));
        }
    }

    [HttpDelete("codes/{grpCd}/{cdId}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteCode(string grpCd, string cdId, CancellationToken cancellationToken)
    {
        var success = await _codeService.DeleteCodeAsync(grpCd, cdId, cancellationToken);
        if (!success)
        {
            return NotFound(ApiResponse<bool>.Fail($"삭제할 코드 '{grpCd} / {cdId}'를 찾을 수 없습니다."));
        }
        return Ok(ApiResponse<bool>.Ok(true, "상세 코드가 삭제되었습니다."));
    }
}
