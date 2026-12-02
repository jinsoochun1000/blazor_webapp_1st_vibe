using Kms.Server.Services;
using Kms.Shared.Common;
using Kms.Shared.DTOs.CommonCode;
using Microsoft.AspNetCore.Mvc;

namespace Kms.Server.Controllers;

[ApiController]
[Route("api/common-codes")]
[Produces("application/json")]
public class CommonCodeController : ControllerBase
{
    private readonly ICommonCodeService _codeService;
    private readonly ILogger<CommonCodeController> _logger;

    public CommonCodeController(ICommonCodeService codeService, ILogger<CommonCodeController> logger)
    {
        _codeService = codeService;
        _logger = logger;
    }

    /// <summary>
    /// 공통 코드 그룹 목록 조회 (페이징 및 검색 지원)
    /// </summary>
    [HttpGet("groups")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CodeGroupDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCodeGroups([FromQuery] CodeGroupQueryDto query)
    {
        var result = await _codeService.GetCodeGroupsAsync(query);
        return Ok(ApiResponse<PagedResult<CodeGroupDto>>.Ok(result));
    }

    /// <summary>
    /// 단일 코드 그룹 상세 조회
    /// </summary>
    [HttpGet("groups/{groupId}")]
    [ProducesResponseType(typeof(ApiResponse<CodeGroupDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCodeGroupById(string groupId)
    {
        var group = await _codeService.GetCodeGroupByIdAsync(groupId);
        if (group == null)
        {
            return NotFound(ApiResponse.Fail($"코드 그룹 '{groupId}'을(를) 찾을 수 없습니다."));
        }
        return Ok(ApiResponse<CodeGroupDto>.Ok(group));
    }

    /// <summary>
    /// 신규 코드 그룹 등록
    /// </summary>
    [HttpPost("groups")]
    [ProducesResponseType(typeof(ApiResponse<CodeGroupDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCodeGroup([FromBody] CreateCodeGroupDto dto)
    {
        if (!ModelState.IsValid)
        {
            var firstError = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "입력값이 올바르지 않습니다.";
            return BadRequest(ApiResponse.Fail(firstError));
        }

        var result = await _codeService.CreateCodeGroupAsync(dto, "Admin");
        if (!result.Success)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }

    /// <summary>
    /// 코드 그룹 정보 수정
    /// </summary>
    [HttpPut("groups/{groupId}")]
    [ProducesResponseType(typeof(ApiResponse<CodeGroupDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateCodeGroup(string groupId, [FromBody] UpdateCodeGroupDto dto)
    {
        if (!ModelState.IsValid)
        {
            var firstError = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "입력값이 올바르지 않습니다.";
            return BadRequest(ApiResponse.Fail(firstError));
        }

        var result = await _codeService.UpdateCodeGroupAsync(groupId, dto, "Admin");
        if (!result.Success)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }

    /// <summary>
    /// 코드 그룹 삭제 (하위 상세코드 포함)
    /// </summary>
    [HttpDelete("groups/{groupId}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteCodeGroup(string groupId)
    {
        var result = await _codeService.DeleteCodeGroupAsync(groupId);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }

    /// <summary>
    /// 특정 그룹에 속한 상세 코드 목록 조회
    /// </summary>
    [HttpGet("details")]
    [ProducesResponseType(typeof(ApiResponse<List<CodeDetailDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCodeDetails([FromQuery] CodeDetailQueryDto query)
    {
        var details = await _codeService.GetCodeDetailsAsync(query);
        return Ok(ApiResponse<List<CodeDetailDto>>.Ok(details));
    }

    /// <summary>
    /// 특정 상세 코드 단건 조회
    /// </summary>
    [HttpGet("groups/{groupId}/details/{code}")]
    [ProducesResponseType(typeof(ApiResponse<CodeDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCodeDetail(string groupId, string code)
    {
        var detail = await _codeService.GetCodeDetailAsync(groupId, code);
        if (detail == null)
        {
            return NotFound(ApiResponse.Fail($"상세 코드 '{groupId}' / '{code}'을(를) 찾을 수 없습니다."));
        }
        return Ok(ApiResponse<CodeDetailDto>.Ok(detail));
    }

    /// <summary>
    /// 신규 상세 코드 등록
    /// </summary>
    [HttpPost("details")]
    [ProducesResponseType(typeof(ApiResponse<CodeDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCodeDetail([FromBody] CreateCodeDetailDto dto)
    {
        if (!ModelState.IsValid)
        {
            var firstError = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "입력값이 올바르지 않습니다.";
            return BadRequest(ApiResponse.Fail(firstError));
        }

        var result = await _codeService.CreateCodeDetailAsync(dto, "Admin");
        if (!result.Success)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }

    /// <summary>
    /// 상세 코드 정보 수정
    /// </summary>
    [HttpPut("groups/{groupId}/details/{code}")]
    [ProducesResponseType(typeof(ApiResponse<CodeDetailDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateCodeDetail(string groupId, string code, [FromBody] UpdateCodeDetailDto dto)
    {
        if (!ModelState.IsValid)
        {
            var firstError = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "입력값이 올바르지 않습니다.";
            return BadRequest(ApiResponse.Fail(firstError));
        }

        var result = await _codeService.UpdateCodeDetailAsync(groupId, code, dto, "Admin");
        if (!result.Success)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }

    /// <summary>
    /// 상세 코드 삭제
    /// </summary>
    [HttpDelete("groups/{groupId}/details/{code}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteCodeDetail(string groupId, string code)
    {
        var result = await _codeService.DeleteCodeDetailAsync(groupId, code);
        if (!result.Success)
        {
            return BadRequest(result);
        }
        return Ok(result);
    }

    /// <summary>
    /// 룩업용 활성 코드 목록 조회 (드롭다운/셀렉트박스 연동용)
    /// </summary>
    [HttpGet("lookup/{groupId}")]
    [ProducesResponseType(typeof(ApiResponse<List<CodeDetailDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLookupCodes(string groupId)
    {
        var list = await _codeService.GetLookupCodesAsync(groupId);
        return Ok(ApiResponse<List<CodeDetailDto>>.Ok(list));
    }
}
