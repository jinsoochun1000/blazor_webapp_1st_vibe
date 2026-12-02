using Kms.Server.Data;
using Kms.Shared.Common;
using Kms.Shared.DTOs.CommonCode;
using Kms.Shared.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kms.Server.Services;

public class CommonCodeService : ICommonCodeService
{
    private readonly KmsDbContext _context;
    private readonly ILogger<CommonCodeService> _logger;

    public CommonCodeService(KmsDbContext context, ILogger<CommonCodeService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResult<CodeGroupDto>> GetCodeGroupsAsync(CodeGroupQueryDto query)
    {
        var dbQuery = _context.SysCodeGroups.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.SearchKeyword))
        {
            var keyword = query.SearchKeyword.Trim();
            dbQuery = dbQuery.Where(g => g.GroupId.Contains(keyword) || g.GroupName.Contains(keyword) || (g.Description != null && g.Description.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(query.UseYn) && query.UseYn != "ALL")
        {
            dbQuery = dbQuery.Where(g => g.UseYn == query.UseYn);
        }

        var totalCount = await dbQuery.CountAsync();

        var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        var pageSize = query.PageSize <= 0 ? 10 : query.PageSize;

        var items = await dbQuery
            .OrderBy(g => g.SortOrder)
            .ThenBy(g => g.GroupId)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .Select(g => new CodeGroupDto
            {
                GroupId = g.GroupId,
                GroupName = g.GroupName,
                Description = g.Description,
                UseYn = g.UseYn,
                SortOrder = g.SortOrder,
                CreatedAt = g.CreatedAt,
                CreatedBy = g.CreatedBy,
                UpdatedAt = g.UpdatedAt,
                UpdatedBy = g.UpdatedBy,
                DetailCount = g.CodeDetails.Count
            })
            .ToListAsync();

        return new PagedResult<CodeGroupDto>(items, totalCount, pageIndex, pageSize);
    }

    public async Task<CodeGroupDto?> GetCodeGroupByIdAsync(string groupId)
    {
        var group = await _context.SysCodeGroups
            .AsNoTracking()
            .Include(g => g.CodeDetails)
            .FirstOrDefaultAsync(g => g.GroupId == groupId);

        if (group == null) return null;

        return new CodeGroupDto
        {
            GroupId = group.GroupId,
            GroupName = group.GroupName,
            Description = group.Description,
            UseYn = group.UseYn,
            SortOrder = group.SortOrder,
            CreatedAt = group.CreatedAt,
            CreatedBy = group.CreatedBy,
            UpdatedAt = group.UpdatedAt,
            UpdatedBy = group.UpdatedBy,
            DetailCount = group.CodeDetails.Count
        };
    }

    public async Task<ApiResponse<CodeGroupDto>> CreateCodeGroupAsync(CreateCodeGroupDto dto, string userId = "SYSTEM")
    {
        var exists = await _context.SysCodeGroups.AnyAsync(g => g.GroupId == dto.GroupId);
        if (exists)
        {
            return ApiResponse<CodeGroupDto>.Fail($"이미 존재하는 그룹 코드입니다: '{dto.GroupId}'", "DUPLICATE_GROUP_ID");
        }

        var group = new SysCodeGroup
        {
            GroupId = dto.GroupId.Trim().ToUpper(),
            GroupName = dto.GroupName.Trim(),
            Description = dto.Description?.Trim(),
            UseYn = dto.UseYn,
            SortOrder = dto.SortOrder,
            CreatedAt = DateTime.Now,
            CreatedBy = userId
        };

        _context.SysCodeGroups.Add(group);
        await _context.SaveChangesAsync();

        var resultDto = new CodeGroupDto
        {
            GroupId = group.GroupId,
            GroupName = group.GroupName,
            Description = group.Description,
            UseYn = group.UseYn,
            SortOrder = group.SortOrder,
            CreatedAt = group.CreatedAt,
            CreatedBy = group.CreatedBy,
            DetailCount = 0
        };

        return ApiResponse<CodeGroupDto>.Ok(resultDto, "코드 그룹이 성공적으로 등록되었습니다.");
    }

    public async Task<ApiResponse<CodeGroupDto>> UpdateCodeGroupAsync(string groupId, UpdateCodeGroupDto dto, string userId = "SYSTEM")
    {
        var group = await _context.SysCodeGroups.FirstOrDefaultAsync(g => g.GroupId == groupId);
        if (group == null)
        {
            return ApiResponse<CodeGroupDto>.Fail($"해당 코드 그룹을 찾을 수 없습니다: '{groupId}'", "NOT_FOUND");
        }

        group.GroupName = dto.GroupName.Trim();
        group.Description = dto.Description?.Trim();
        group.UseYn = dto.UseYn;
        group.SortOrder = dto.SortOrder;
        group.UpdatedAt = DateTime.Now;
        group.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        var resultDto = new CodeGroupDto
        {
            GroupId = group.GroupId,
            GroupName = group.GroupName,
            Description = group.Description,
            UseYn = group.UseYn,
            SortOrder = group.SortOrder,
            CreatedAt = group.CreatedAt,
            CreatedBy = group.CreatedBy,
            UpdatedAt = group.UpdatedAt,
            UpdatedBy = group.UpdatedBy,
            DetailCount = await _context.SysCodeDetails.CountAsync(d => d.GroupId == groupId)
        };

        return ApiResponse<CodeGroupDto>.Ok(resultDto, "코드 그룹이 성공적으로 수정되었습니다.");
    }

    public async Task<ApiResponse> DeleteCodeGroupAsync(string groupId)
    {
        var group = await _context.SysCodeGroups
            .Include(g => g.CodeDetails)
            .FirstOrDefaultAsync(g => g.GroupId == groupId);

        if (group == null)
        {
            return ApiResponse.Fail($"삭제할 코드 그룹을 찾을 수 없습니다: '{groupId}'", "NOT_FOUND");
        }

        // 하위 상세코드와 함께 삭제 (Cascade)
        _context.SysCodeGroups.Remove(group);
        await _context.SaveChangesAsync();

        return ApiResponse.Ok("코드 그룹 및 하위 상세 코드가 삭제되었습니다.");
    }

    public async Task<List<CodeDetailDto>> GetCodeDetailsAsync(CodeDetailQueryDto query)
    {
        var dbQuery = _context.SysCodeDetails.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.GroupId))
        {
            dbQuery = dbQuery.Where(d => d.GroupId == query.GroupId);
        }

        if (!string.IsNullOrWhiteSpace(query.SearchKeyword))
        {
            var keyword = query.SearchKeyword.Trim();
            dbQuery = dbQuery.Where(d => d.Code.Contains(keyword) || d.CodeName.Contains(keyword) || (d.Description != null && d.Description.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(query.UseYn) && query.UseYn != "ALL")
        {
            dbQuery = dbQuery.Where(d => d.UseYn == query.UseYn);
        }

        return await dbQuery
            .OrderBy(d => d.SortOrder)
            .ThenBy(d => d.Code)
            .Select(d => new CodeDetailDto
            {
                GroupId = d.GroupId,
                Code = d.Code,
                CodeName = d.CodeName,
                CodeValue = d.CodeValue,
                Attr1 = d.Attr1,
                Attr2 = d.Attr2,
                Attr3 = d.Attr3,
                Description = d.Description,
                UseYn = d.UseYn,
                SortOrder = d.SortOrder,
                CreatedAt = d.CreatedAt,
                CreatedBy = d.CreatedBy,
                UpdatedAt = d.UpdatedAt,
                UpdatedBy = d.UpdatedBy
            })
            .ToListAsync();
    }

    public async Task<CodeDetailDto?> GetCodeDetailAsync(string groupId, string code)
    {
        var detail = await _context.SysCodeDetails
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.GroupId == groupId && d.Code == code);

        if (detail == null) return null;

        return new CodeDetailDto
        {
            GroupId = detail.GroupId,
            Code = detail.Code,
            CodeName = detail.CodeName,
            CodeValue = detail.CodeValue,
            Attr1 = detail.Attr1,
            Attr2 = detail.Attr2,
            Attr3 = detail.Attr3,
            Description = detail.Description,
            UseYn = detail.UseYn,
            SortOrder = detail.SortOrder,
            CreatedAt = detail.CreatedAt,
            CreatedBy = detail.CreatedBy,
            UpdatedAt = detail.UpdatedAt,
            UpdatedBy = detail.UpdatedBy
        };
    }

    public async Task<ApiResponse<CodeDetailDto>> CreateCodeDetailAsync(CreateCodeDetailDto dto, string userId = "SYSTEM")
    {
        var groupExists = await _context.SysCodeGroups.AnyAsync(g => g.GroupId == dto.GroupId);
        if (!groupExists)
        {
            return ApiResponse<CodeDetailDto>.Fail($"존재하지 않는 코드 그룹입니다: '{dto.GroupId}'", "GROUP_NOT_FOUND");
        }

        var exists = await _context.SysCodeDetails.AnyAsync(d => d.GroupId == dto.GroupId && d.Code == dto.Code);
        if (exists)
        {
            return ApiResponse<CodeDetailDto>.Fail($"이미 등록된 상세 코드입니다: '{dto.Code}'", "DUPLICATE_CODE");
        }

        var detail = new SysCodeDetail
        {
            GroupId = dto.GroupId,
            Code = dto.Code.Trim(),
            CodeName = dto.CodeName.Trim(),
            CodeValue = dto.CodeValue?.Trim(),
            Attr1 = dto.Attr1?.Trim(),
            Attr2 = dto.Attr2?.Trim(),
            Attr3 = dto.Attr3?.Trim(),
            Description = dto.Description?.Trim(),
            UseYn = dto.UseYn,
            SortOrder = dto.SortOrder,
            CreatedAt = DateTime.Now,
            CreatedBy = userId
        };

        _context.SysCodeDetails.Add(detail);
        await _context.SaveChangesAsync();

        var resultDto = new CodeDetailDto
        {
            GroupId = detail.GroupId,
            Code = detail.Code,
            CodeName = detail.CodeName,
            CodeValue = detail.CodeValue,
            Attr1 = detail.Attr1,
            Attr2 = detail.Attr2,
            Attr3 = detail.Attr3,
            Description = detail.Description,
            UseYn = detail.UseYn,
            SortOrder = detail.SortOrder,
            CreatedAt = detail.CreatedAt,
            CreatedBy = detail.CreatedBy
        };

        return ApiResponse<CodeDetailDto>.Ok(resultDto, "상세 코드가 성공적으로 등록되었습니다.");
    }

    public async Task<ApiResponse<CodeDetailDto>> UpdateCodeDetailAsync(string groupId, string code, UpdateCodeDetailDto dto, string userId = "SYSTEM")
    {
        var detail = await _context.SysCodeDetails.FirstOrDefaultAsync(d => d.GroupId == groupId && d.Code == code);
        if (detail == null)
        {
            return ApiResponse<CodeDetailDto>.Fail($"해당 상세 코드를 찾을 수 없습니다: '{groupId}' / '{code}'", "NOT_FOUND");
        }

        detail.CodeName = dto.CodeName.Trim();
        detail.CodeValue = dto.CodeValue?.Trim();
        detail.Attr1 = dto.Attr1?.Trim();
        detail.Attr2 = dto.Attr2?.Trim();
        detail.Attr3 = dto.Attr3?.Trim();
        detail.Description = dto.Description?.Trim();
        detail.UseYn = dto.UseYn;
        detail.SortOrder = dto.SortOrder;
        detail.UpdatedAt = DateTime.Now;
        detail.UpdatedBy = userId;

        await _context.SaveChangesAsync();

        var resultDto = new CodeDetailDto
        {
            GroupId = detail.GroupId,
            Code = detail.Code,
            CodeName = detail.CodeName,
            CodeValue = detail.CodeValue,
            Attr1 = detail.Attr1,
            Attr2 = detail.Attr2,
            Attr3 = detail.Attr3,
            Description = detail.Description,
            UseYn = detail.UseYn,
            SortOrder = detail.SortOrder,
            CreatedAt = detail.CreatedAt,
            CreatedBy = detail.CreatedBy,
            UpdatedAt = detail.UpdatedAt,
            UpdatedBy = detail.UpdatedBy
        };

        return ApiResponse<CodeDetailDto>.Ok(resultDto, "상세 코드가 성공적으로 수정되었습니다.");
    }

    public async Task<ApiResponse> DeleteCodeDetailAsync(string groupId, string code)
    {
        var detail = await _context.SysCodeDetails.FirstOrDefaultAsync(d => d.GroupId == groupId && d.Code == code);
        if (detail == null)
        {
            return ApiResponse.Fail($"삭제할 상세 코드를 찾을 수 없습니다: '{groupId}' / '{code}'", "NOT_FOUND");
        }

        _context.SysCodeDetails.Remove(detail);
        await _context.SaveChangesAsync();

        return ApiResponse.Ok("상세 코드가 삭제되었습니다.");
    }

    public async Task<List<CodeDetailDto>> GetLookupCodesAsync(string groupId)
    {
        return await _context.SysCodeDetails
            .AsNoTracking()
            .Where(d => d.GroupId == groupId && d.UseYn == "Y")
            .OrderBy(d => d.SortOrder)
            .ThenBy(d => d.Code)
            .Select(d => new CodeDetailDto
            {
                GroupId = d.GroupId,
                Code = d.Code,
                CodeName = d.CodeName,
                CodeValue = d.CodeValue,
                SortOrder = d.SortOrder,
                UseYn = d.UseYn
            })
            .ToListAsync();
    }
}
