using Microsoft.EntityFrameworkCore;
using KmsSystem.Server.Data.Context;
using KmsSystem.Server.Data.Entities;
using KmsSystem.Shared.Models;

namespace KmsSystem.Server.Services;

public class CommonCodeService : ICommonCodeService
{
    private readonly KmsDbContext _context;
    private readonly ILogger<CommonCodeService> _logger;

    public CommonCodeService(KmsDbContext context, ILogger<CommonCodeService> logger)
    {
        _context = context;
        _logger = logger;
    }

    #region 코드 그룹 CRUD

    public async Task<List<CommonGroupDto>> GetGroupsAsync(string? searchKeyword = null)
    {
        var query = _context.CommGrps
            .Include(g => g.DetailCodes)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(searchKeyword))
        {
            var keyword = searchKeyword.Trim().ToUpper();
            query = query.Where(g => g.GrpCd.ToUpper().Contains(keyword) || g.GrpNm.ToUpper().Contains(keyword));
        }

        var list = await query
            .OrderBy(g => g.DispOrd)
            .ThenBy(g => g.GrpCd)
            .ToListAsync();

        return list.Select(g => new CommonGroupDto
        {
            GrpCd = g.GrpCd,
            GrpNm = g.GrpNm,
            GrpDesc = g.GrpDesc,
            DispOrd = g.DispOrd,
            UseYn = g.UseYn,
            DetailCount = g.DetailCodes.Count,
            RegId = g.RegId,
            RegDt = g.RegDt,
            ModId = g.ModId,
            ModDt = g.ModDt
        }).ToList();
    }

    public async Task<CommonGroupDto?> GetGroupAsync(string grpCd)
    {
        var normalized = grpCd.Trim().ToUpper();
        var g = await _context.CommGrps
            .Include(x => x.DetailCodes)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.GrpCd.ToUpper() == normalized);

        if (g == null) return null;

        return new CommonGroupDto
        {
            GrpCd = g.GrpCd,
            GrpNm = g.GrpNm,
            GrpDesc = g.GrpDesc,
            DispOrd = g.DispOrd,
            UseYn = g.UseYn,
            DetailCount = g.DetailCodes.Count,
            RegId = g.RegId,
            RegDt = g.RegDt,
            ModId = g.ModId,
            ModDt = g.ModDt
        };
    }

    public async Task<CommonGroupDto> CreateGroupAsync(CommonGroupSaveDto dto, string userId)
    {
        var normalizedGrpCd = dto.GrpCd.Trim().ToUpper();

        var exists = await _context.CommGrps.AnyAsync(g => g.GrpCd.ToUpper() == normalizedGrpCd);
        if (exists)
        {
            throw new InvalidOperationException($"이미 존재하는 그룹 코드입니다: {normalizedGrpCd}");
        }

        var entity = new TbCommGrp
        {
            GrpCd = normalizedGrpCd,
            GrpNm = dto.GrpNm.Trim(),
            GrpDesc = dto.GrpDesc?.Trim(),
            DispOrd = dto.DispOrd,
            UseYn = string.IsNullOrWhiteSpace(dto.UseYn) ? "Y" : dto.UseYn.ToUpper(),
            RegId = string.IsNullOrWhiteSpace(userId) ? "SYSTEM" : userId,
            RegDt = DateTime.Now
        };

        _context.CommGrps.Add(entity);
        await _context.SaveChangesAsync();

        return new CommonGroupDto
        {
            GrpCd = entity.GrpCd,
            GrpNm = entity.GrpNm,
            GrpDesc = entity.GrpDesc,
            DispOrd = entity.DispOrd,
            UseYn = entity.UseYn,
            DetailCount = 0,
            RegId = entity.RegId,
            RegDt = entity.RegDt
        };
    }

    public async Task<CommonGroupDto> UpdateGroupAsync(string grpCd, CommonGroupSaveDto dto, string userId)
    {
        var normalizedGrpCd = grpCd.Trim().ToUpper();
        var entity = await _context.CommGrps
            .Include(g => g.DetailCodes)
            .FirstOrDefaultAsync(g => g.GrpCd.ToUpper() == normalizedGrpCd);

        if (entity == null)
        {
            throw new KeyNotFoundException($"수정할 그룹 코드를 찾을 수 없습니다: {grpCd}");
        }

        entity.GrpNm = dto.GrpNm.Trim();
        entity.GrpDesc = dto.GrpDesc?.Trim();
        entity.DispOrd = dto.DispOrd;
        entity.UseYn = string.IsNullOrWhiteSpace(dto.UseYn) ? "Y" : dto.UseYn.ToUpper();
        entity.ModId = string.IsNullOrWhiteSpace(userId) ? "SYSTEM" : userId;
        entity.ModDt = DateTime.Now;

        await _context.SaveChangesAsync();

        return new CommonGroupDto
        {
            GrpCd = entity.GrpCd,
            GrpNm = entity.GrpNm,
            GrpDesc = entity.GrpDesc,
            DispOrd = entity.DispOrd,
            UseYn = entity.UseYn,
            DetailCount = entity.DetailCodes.Count,
            RegId = entity.RegId,
            RegDt = entity.RegDt,
            ModId = entity.ModId,
            ModDt = entity.ModDt
        };
    }

    public async Task<bool> DeleteGroupAsync(string grpCd)
    {
        var normalizedGrpCd = grpCd.Trim().ToUpper();
        var entity = await _context.CommGrps
            .Include(g => g.DetailCodes)
            .FirstOrDefaultAsync(g => g.GrpCd.ToUpper() == normalizedGrpCd);

        if (entity == null)
        {
            return false;
        }

        _context.CommGrps.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    #endregion

    #region 상세 코드 CRUD

    public async Task<List<CommonCodeDto>> GetCodesByGroupAsync(string grpCd, string? searchKeyword = null)
    {
        var normalizedGrpCd = grpCd.Trim().ToUpper();
        var query = _context.CommCds
            .Include(c => c.Group)
            .AsNoTracking()
            .Where(c => c.GrpCd.ToUpper() == normalizedGrpCd);

        if (!string.IsNullOrWhiteSpace(searchKeyword))
        {
            var keyword = searchKeyword.Trim().ToUpper();
            query = query.Where(c => c.CdId.ToUpper().Contains(keyword) || c.CdNm.ToUpper().Contains(keyword));
        }

        var list = await query
            .OrderBy(c => c.DispOrd)
            .ThenBy(c => c.CdId)
            .ToListAsync();

        return list.Select(c => new CommonCodeDto
        {
            GrpCd = c.GrpCd,
            GrpNm = c.Group?.GrpNm,
            CdId = c.CdId,
            CdNm = c.CdNm,
            CdEngNm = c.CdEngNm,
            CdDesc = c.CdDesc,
            Attr1 = c.Attr1,
            Attr2 = c.Attr2,
            Attr3 = c.Attr3,
            DispOrd = c.DispOrd,
            UseYn = c.UseYn,
            RegId = c.RegId,
            RegDt = c.RegDt,
            ModId = c.ModId,
            ModDt = c.ModDt
        }).ToList();
    }

    public async Task<CommonCodeDto?> GetCodeAsync(string grpCd, string cdId)
    {
        var normalizedGrp = grpCd.Trim().ToUpper();
        var normalizedCd = cdId.Trim().ToUpper();

        var c = await _context.CommCds
            .Include(x => x.Group)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.GrpCd.ToUpper() == normalizedGrp && x.CdId.ToUpper() == normalizedCd);

        if (c == null) return null;

        return new CommonCodeDto
        {
            GrpCd = c.GrpCd,
            GrpNm = c.Group?.GrpNm,
            CdId = c.CdId,
            CdNm = c.CdNm,
            CdEngNm = c.CdEngNm,
            CdDesc = c.CdDesc,
            Attr1 = c.Attr1,
            Attr2 = c.Attr2,
            Attr3 = c.Attr3,
            DispOrd = c.DispOrd,
            UseYn = c.UseYn,
            RegId = c.RegId,
            RegDt = c.RegDt,
            ModId = c.ModId,
            ModDt = c.ModDt
        };
    }

    public async Task<CommonCodeDto> CreateCodeAsync(CommonCodeSaveDto dto, string userId)
    {
        var normalizedGrp = dto.GrpCd.Trim().ToUpper();
        var normalizedCd = dto.CdId.Trim().ToUpper();

        var grpExists = await _context.CommGrps.AnyAsync(g => g.GrpCd.ToUpper() == normalizedGrp);
        if (!grpExists)
        {
            throw new InvalidOperationException($"상위 그룹 코드가 존재하지 않습니다: {normalizedGrp}");
        }

        var exists = await _context.CommCds.AnyAsync(c => c.GrpCd.ToUpper() == normalizedGrp && c.CdId.ToUpper() == normalizedCd);
        if (exists)
        {
            throw new InvalidOperationException($"이미 존재하는 상세 코드입니다: {normalizedCd} (그룹: {normalizedGrp})");
        }

        var entity = new TbCommCd
        {
            GrpCd = normalizedGrp,
            CdId = normalizedCd,
            CdNm = dto.CdNm.Trim(),
            CdEngNm = dto.CdEngNm?.Trim(),
            CdDesc = dto.CdDesc?.Trim(),
            Attr1 = dto.Attr1?.Trim(),
            Attr2 = dto.Attr2?.Trim(),
            Attr3 = dto.Attr3?.Trim(),
            DispOrd = dto.DispOrd,
            UseYn = string.IsNullOrWhiteSpace(dto.UseYn) ? "Y" : dto.UseYn.ToUpper(),
            RegId = string.IsNullOrWhiteSpace(userId) ? "SYSTEM" : userId,
            RegDt = DateTime.Now
        };

        _context.CommCds.Add(entity);
        await _context.SaveChangesAsync();

        return new CommonCodeDto
        {
            GrpCd = entity.GrpCd,
            CdId = entity.CdId,
            CdNm = entity.CdNm,
            CdEngNm = entity.CdEngNm,
            CdDesc = entity.CdDesc,
            Attr1 = entity.Attr1,
            Attr2 = entity.Attr2,
            Attr3 = entity.Attr3,
            DispOrd = entity.DispOrd,
            UseYn = entity.UseYn,
            RegId = entity.RegId,
            RegDt = entity.RegDt
        };
    }

    public async Task<CommonCodeDto> UpdateCodeAsync(string grpCd, string cdId, CommonCodeSaveDto dto, string userId)
    {
        var normalizedGrp = grpCd.Trim().ToUpper();
        var normalizedCd = cdId.Trim().ToUpper();

        var entity = await _context.CommCds
            .FirstOrDefaultAsync(c => c.GrpCd.ToUpper() == normalizedGrp && c.CdId.ToUpper() == normalizedCd);

        if (entity == null)
        {
            throw new KeyNotFoundException($"수정할 상세 코드를 찾을 수 없습니다: {cdId} (그룹: {grpCd})");
        }

        entity.CdNm = dto.CdNm.Trim();
        entity.CdEngNm = dto.CdEngNm?.Trim();
        entity.CdDesc = dto.CdDesc?.Trim();
        entity.Attr1 = dto.Attr1?.Trim();
        entity.Attr2 = dto.Attr2?.Trim();
        entity.Attr3 = dto.Attr3?.Trim();
        entity.DispOrd = dto.DispOrd;
        entity.UseYn = string.IsNullOrWhiteSpace(dto.UseYn) ? "Y" : dto.UseYn.ToUpper();
        entity.ModId = string.IsNullOrWhiteSpace(userId) ? "SYSTEM" : userId;
        entity.ModDt = DateTime.Now;

        await _context.SaveChangesAsync();

        return new CommonCodeDto
        {
            GrpCd = entity.GrpCd,
            CdId = entity.CdId,
            CdNm = entity.CdNm,
            CdEngNm = entity.CdEngNm,
            CdDesc = entity.CdDesc,
            Attr1 = entity.Attr1,
            Attr2 = entity.Attr2,
            Attr3 = entity.Attr3,
            DispOrd = entity.DispOrd,
            UseYn = entity.UseYn,
            RegId = entity.RegId,
            RegDt = entity.RegDt,
            ModId = entity.ModId,
            ModDt = entity.ModDt
        };
    }

    public async Task<bool> DeleteCodeAsync(string grpCd, string cdId)
    {
        var normalizedGrp = grpCd.Trim().ToUpper();
        var normalizedCd = cdId.Trim().ToUpper();

        var entity = await _context.CommCds
            .FirstOrDefaultAsync(c => c.GrpCd.ToUpper() == normalizedGrp && c.CdId.ToUpper() == normalizedCd);

        if (entity == null)
        {
            return false;
        }

        _context.CommCds.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    #endregion
}
