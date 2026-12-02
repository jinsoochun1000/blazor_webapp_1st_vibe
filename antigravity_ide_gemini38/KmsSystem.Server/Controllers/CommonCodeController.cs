using Microsoft.AspNetCore.Mvc;
using KmsSystem.Server.Services;
using KmsSystem.Shared.Models;

namespace KmsSystem.Server.Controllers;

[ApiController]
[Route("api/common-code")]
public class CommonCodeController : ControllerBase
{
    private readonly ICommonCodeService _codeService;
    private readonly ILogger<CommonCodeController> _logger;

    public CommonCodeController(ICommonCodeService codeService, ILogger<CommonCodeController> logger)
    {
        _codeService = codeService;
        _logger = logger;
    }

    #region 그룹 코드 API

    /// <summary>
    /// 공통 코드 그룹 목록 조회
    /// </summary>
    [HttpGet("groups")]
    public async Task<ActionResult<ApiResponse<List<CommonGroupDto>>>> GetGroups([FromQuery] string? searchKeyword = null)
    {
        try
        {
            var groups = await _codeService.GetGroupsAsync(searchKeyword);
            return Ok(ApiResponse<List<CommonGroupDto>>.Ok(groups));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "코드 그룹 목록 조회 오류");
            return StatusCode(500, ApiResponse<List<CommonGroupDto>>.Fail($"그룹 목록 조회 실패: {ex.Message}"));
        }
    }

    /// <summary>
    /// 공통 코드 그룹 단건 조회
    /// </summary>
    [HttpGet("groups/{grpCd}")]
    public async Task<ActionResult<ApiResponse<CommonGroupDto>>> GetGroup(string grpCd)
    {
        try
        {
            var group = await _codeService.GetGroupAsync(grpCd);
            if (group == null)
            {
                return NotFound(ApiResponse<CommonGroupDto>.Fail($"그룹 코드를 찾을 수 없습니다: {grpCd}"));
            }
            return Ok(ApiResponse<CommonGroupDto>.Ok(group));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "코드 그룹 조회 오류: {GrpCd}", grpCd);
            return StatusCode(500, ApiResponse<CommonGroupDto>.Fail($"그룹 조회 실패: {ex.Message}"));
        }
    }

    /// <summary>
    /// 공통 코드 그룹 등록
    /// </summary>
    [HttpPost("groups")]
    public async Task<ActionResult<ApiResponse<CommonGroupDto>>> CreateGroup([FromBody] CommonGroupSaveDto dto, [FromHeader(Name = "X-User-Id")] string? userId = null)
    {
        if (!ModelState.IsValid)
        {
            var errors = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return BadRequest(ApiResponse<CommonGroupDto>.Fail(errors));
        }

        try
        {
            var created = await _codeService.CreateGroupAsync(dto, userId ?? "SYSTEM");
            return CreatedAtAction(nameof(GetGroup), new { grpCd = created.GrpCd }, ApiResponse<CommonGroupDto>.Ok(created, "그룹 코드가 성공적으로 등록되었습니다."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<CommonGroupDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "코드 그룹 등록 오류");
            return StatusCode(500, ApiResponse<CommonGroupDto>.Fail($"그룹 등록 실패: {ex.Message}"));
        }
    }

    /// <summary>
    /// 공통 코드 그룹 수정
    /// </summary>
    [HttpPut("groups/{grpCd}")]
    public async Task<ActionResult<ApiResponse<CommonGroupDto>>> UpdateGroup(string grpCd, [FromBody] CommonGroupSaveDto dto, [FromHeader(Name = "X-User-Id")] string? userId = null)
    {
        if (!ModelState.IsValid)
        {
            var errors = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return BadRequest(ApiResponse<CommonGroupDto>.Fail(errors));
        }

        try
        {
            var updated = await _codeService.UpdateGroupAsync(grpCd, dto, userId ?? "SYSTEM");
            return Ok(ApiResponse<CommonGroupDto>.Ok(updated, "그룹 코드가 성공적으로 수정되었습니다."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<CommonGroupDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "코드 그룹 수정 오류: {GrpCd}", grpCd);
            return StatusCode(500, ApiResponse<CommonGroupDto>.Fail($"그룹 수정 실패: {ex.Message}"));
        }
    }

    /// <summary>
    /// 공통 코드 그룹 삭제
    /// </summary>
    [HttpDelete("groups/{grpCd}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteGroup(string grpCd)
    {
        try
        {
            var deleted = await _codeService.DeleteGroupAsync(grpCd);
            if (!deleted)
            {
                return NotFound(ApiResponse<bool>.Fail($"삭제할 그룹 코드를 찾을 수 없습니다: {grpCd}"));
            }
            return Ok(ApiResponse<bool>.Ok(true, "그룹 코드가 성공적으로 삭제되었습니다."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "코드 그룹 삭제 오류: {GrpCd}", grpCd);
            return StatusCode(500, ApiResponse<bool>.Fail($"그룹 삭제 실패: {ex.Message}"));
        }
    }

    #endregion

    #region 상세 코드 API

    /// <summary>
    /// 그룹별 상세 코드 목록 조회
    /// </summary>
    [HttpGet("groups/{grpCd}/codes")]
    public async Task<ActionResult<ApiResponse<List<CommonCodeDto>>>> GetCodes(string grpCd, [FromQuery] string? searchKeyword = null)
    {
        try
        {
            var codes = await _codeService.GetCodesByGroupAsync(grpCd, searchKeyword);
            return Ok(ApiResponse<List<CommonCodeDto>>.Ok(codes));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "상세 코드 목록 조회 오류: {GrpCd}", grpCd);
            return StatusCode(500, ApiResponse<List<CommonCodeDto>>.Fail($"상세 코드 목록 조회 실패: {ex.Message}"));
        }
    }

    /// <summary>
    /// 상세 코드 단건 조회
    /// </summary>
    [HttpGet("groups/{grpCd}/codes/{cdId}")]
    public async Task<ActionResult<ApiResponse<CommonCodeDto>>> GetCode(string grpCd, string cdId)
    {
        try
        {
            var code = await _codeService.GetCodeAsync(grpCd, cdId);
            if (code == null)
            {
                return NotFound(ApiResponse<CommonCodeDto>.Fail($"상세 코드를 찾을 수 없습니다: {cdId}"));
            }
            return Ok(ApiResponse<CommonCodeDto>.Ok(code));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "상세 코드 조회 오류: {GrpCd}/{CdId}", grpCd, cdId);
            return StatusCode(500, ApiResponse<CommonCodeDto>.Fail($"상세 코드 조회 실패: {ex.Message}"));
        }
    }

    /// <summary>
    /// 상세 코드 등록
    /// </summary>
    [HttpPost("groups/{grpCd}/codes")]
    public async Task<ActionResult<ApiResponse<CommonCodeDto>>> CreateCode(string grpCd, [FromBody] CommonCodeSaveDto dto, [FromHeader(Name = "X-User-Id")] string? userId = null)
    {
        dto.GrpCd = grpCd; // 경로의 grpCd 바인딩

        if (!ModelState.IsValid)
        {
            var errors = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return BadRequest(ApiResponse<CommonCodeDto>.Fail(errors));
        }

        try
        {
            var created = await _codeService.CreateCodeAsync(dto, userId ?? "SYSTEM");
            return CreatedAtAction(nameof(GetCode), new { grpCd = created.GrpCd, cdId = created.CdId }, ApiResponse<CommonCodeDto>.Ok(created, "상세 코드가 성공적으로 등록되었습니다."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<CommonCodeDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "상세 코드 등록 오류: {GrpCd}", grpCd);
            return StatusCode(500, ApiResponse<CommonCodeDto>.Fail($"상세 코드 등록 실패: {ex.Message}"));
        }
    }

    /// <summary>
    /// 상세 코드 수정
    /// </summary>
    [HttpPut("groups/{grpCd}/codes/{cdId}")]
    public async Task<ActionResult<ApiResponse<CommonCodeDto>>> UpdateCode(string grpCd, string cdId, [FromBody] CommonCodeSaveDto dto, [FromHeader(Name = "X-User-Id")] string? userId = null)
    {
        dto.GrpCd = grpCd;

        if (!ModelState.IsValid)
        {
            var errors = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return BadRequest(ApiResponse<CommonCodeDto>.Fail(errors));
        }

        try
        {
            var updated = await _codeService.UpdateCodeAsync(grpCd, cdId, dto, userId ?? "SYSTEM");
            return Ok(ApiResponse<CommonCodeDto>.Ok(updated, "상세 코드가 성공적으로 수정되었습니다."));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<CommonCodeDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "상세 코드 수정 오류: {GrpCd}/{CdId}", grpCd, cdId);
            return StatusCode(500, ApiResponse<CommonCodeDto>.Fail($"상세 코드 수정 실패: {ex.Message}"));
        }
    }

    /// <summary>
    /// 상세 코드 삭제
    /// </summary>
    [HttpDelete("groups/{grpCd}/codes/{cdId}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteCode(string grpCd, string cdId)
    {
        try
        {
            var deleted = await _codeService.DeleteCodeAsync(grpCd, cdId);
            if (!deleted)
            {
                return NotFound(ApiResponse<bool>.Fail($"삭제할 상세 코드를 찾을 수 없습니다: {cdId}"));
            }
            return Ok(ApiResponse<bool>.Ok(true, "상세 코드가 성공적으로 삭제되었습니다."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "상세 코드 삭제 오류: {GrpCd}/{CdId}", grpCd, cdId);
            return StatusCode(500, ApiResponse<bool>.Fail($"상세 코드 삭제 실패: {ex.Message}"));
        }
    }

    #endregion
}
