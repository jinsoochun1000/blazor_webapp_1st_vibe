using Microsoft.EntityFrameworkCore;
using Kms.Server.Data;
using Kms.Server.Data.Entities;
using Kms.Shared.Models;

namespace Kms.Server.Services;

public interface ICommonCodeService
{
    // Group CRUD
    Task<List<CommonGroupDto>> GetGroupsAsync(string? search = null, CancellationToken cancellationToken = default);
    Task<CommonGroupDto?> GetGroupByCodeAsync(string grpCd, CancellationToken cancellationToken = default);
    Task<CommonGroupDto> CreateGroupAsync(CreateCommonGroupDto dto, string operatorId = "SYSTEM", CancellationToken cancellationToken = default);
    Task<CommonGroupDto> UpdateGroupAsync(string grpCd, UpdateCommonGroupDto dto, string operatorId = "SYSTEM", CancellationToken cancellationToken = default);
    Task<bool> DeleteGroupAsync(string grpCd, CancellationToken cancellationToken = default);

    // Code CRUD
    Task<List<CommonCodeDto>> GetCodesByGroupAsync(string grpCd, string? search = null, CancellationToken cancellationToken = default);
    Task<List<CommonCodeDto>> GetAllCodesAsync(string? search = null, CancellationToken cancellationToken = default);
    Task<CommonCodeDto?> GetCodeAsync(string grpCd, string cdId, CancellationToken cancellationToken = default);
    Task<CommonCodeDto> CreateCodeAsync(CreateCommonCodeDto dto, string operatorId = "SYSTEM", CancellationToken cancellationToken = default);
    Task<CommonCodeDto> UpdateCodeAsync(string grpCd, string cdId, UpdateCommonCodeDto dto, string operatorId = "SYSTEM", CancellationToken cancellationToken = default);
    Task<bool> DeleteCodeAsync(string grpCd, string cdId, CancellationToken cancellationToken = default);
}

public class CommonCodeService : ICommonCodeService
{
    private readonly KmsDbContext _context;
    private readonly ILogger<CommonCodeService> _logger;

    public CommonCodeService(KmsDbContext context, ILogger<CommonCodeService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public Task<List<CommonGroupDto>> GetGroupsAsync(string? search = null, CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            var query = _context.CommGrps.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(g => g.GrpCd.ToLower().Contains(s) || g.GrpNm.ToLower().Contains(s) || (g.GrpDesc != null && g.GrpDesc.ToLower().Contains(s)));
            }

            var groups = query
                .OrderBy(g => g.DispOrd)
                .ThenBy(g => g.GrpCd)
                .Select(g => new CommonGroupDto
                {
                    GrpCd = g.GrpCd,
                    GrpNm = g.GrpNm,
                    GrpDesc = g.GrpDesc,
                    DispOrd = g.DispOrd,
                    UseYn = g.UseYn,
                    RegId = g.RegId,
                    RegDt = g.RegDt,
                    ModId = g.ModId,
                    ModDt = g.ModDt,
                    CodeCount = g.Codes.Count
                })
                .ToList();

            return groups;
        }, cancellationToken);
    }

    public Task<CommonGroupDto?> GetGroupByCodeAsync(string grpCd, CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            var group = _context.CommGrps.AsNoTracking()
                .Include(g => g.Codes)
                .FirstOrDefault(g => g.GrpCd == grpCd);

            if (group == null) return null;

            return new CommonGroupDto
            {
                GrpCd = group.GrpCd,
                GrpNm = group.GrpNm,
                GrpDesc = group.GrpDesc,
                DispOrd = group.DispOrd,
                UseYn = group.UseYn,
                RegId = group.RegId,
                RegDt = group.RegDt,
                ModId = group.ModId,
                ModDt = group.ModDt,
                CodeCount = group.Codes.Count
            };
        }, cancellationToken);
    }

    public Task<CommonGroupDto> CreateGroupAsync(CreateCommonGroupDto dto, string operatorId = "SYSTEM", CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            var grpCd = dto.GrpCd.Trim().ToUpper();
            var exists = _context.CommGrps.Any(g => g.GrpCd == grpCd);
            if (exists)
            {
                throw new InvalidOperationException($"이미 존재하는 그룹 코드입니다: '{grpCd}'");
            }

            var entity = new TbCommGrp
            {
                GrpCd = grpCd,
                GrpNm = dto.GrpNm.Trim(),
                GrpDesc = dto.GrpDesc?.Trim(),
                DispOrd = dto.DispOrd,
                UseYn = dto.UseYn,
                RegId = operatorId,
                RegDt = DateTime.Now
            };

            _context.CommGrps.Add(entity);
            _context.SaveChanges();

            return new CommonGroupDto
            {
                GrpCd = entity.GrpCd,
                GrpNm = entity.GrpNm,
                GrpDesc = entity.GrpDesc,
                DispOrd = entity.DispOrd,
                UseYn = entity.UseYn,
                RegId = entity.RegId,
                RegDt = entity.RegDt,
                CodeCount = 0
            };
        }, cancellationToken);
    }

    public Task<CommonGroupDto> UpdateGroupAsync(string grpCd, UpdateCommonGroupDto dto, string operatorId = "SYSTEM", CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            var entity = _context.CommGrps.FirstOrDefault(g => g.GrpCd == grpCd);
            if (entity == null)
            {
                throw new KeyNotFoundException($"그룹 코드를 찾을 수 없습니다: '{grpCd}'");
            }

            entity.GrpNm = dto.GrpNm.Trim();
            entity.GrpDesc = dto.GrpDesc?.Trim();
            entity.DispOrd = dto.DispOrd;
            entity.UseYn = dto.UseYn;
            entity.ModId = operatorId;
            entity.ModDt = DateTime.Now;

            _context.SaveChanges();

            var codeCount = _context.CommCds.Count(c => c.GrpCd == grpCd);

            return new CommonGroupDto
            {
                GrpCd = entity.GrpCd,
                GrpNm = entity.GrpNm,
                GrpDesc = entity.GrpDesc,
                DispOrd = entity.DispOrd,
                UseYn = entity.UseYn,
                RegId = entity.RegId,
                RegDt = entity.RegDt,
                ModId = entity.ModId,
                ModDt = entity.ModDt,
                CodeCount = codeCount
            };
        }, cancellationToken);
    }

    public Task<bool> DeleteGroupAsync(string grpCd, CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            var entity = _context.CommGrps
                .Include(g => g.Codes)
                .FirstOrDefault(g => g.GrpCd == grpCd);

            if (entity == null) return false;

            _context.CommCds.RemoveRange(entity.Codes);
            _context.CommGrps.Remove(entity);
            _context.SaveChanges();
            return true;
        }, cancellationToken);
    }

    public Task<List<CommonCodeDto>> GetCodesByGroupAsync(string grpCd, string? search = null, CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            var query = _context.CommCds.AsNoTracking().Where(c => c.GrpCd == grpCd);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(c => c.CdId.ToLower().Contains(s) || c.CdNm.ToLower().Contains(s) || (c.CdDesc != null && c.CdDesc.ToLower().Contains(s)));
            }

            var codes = query
                .OrderBy(c => c.DispOrd)
                .ThenBy(c => c.CdId)
                .Select(c => new CommonCodeDto
                {
                    GrpCd = c.GrpCd,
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
                })
                .ToList();

            return codes;
        }, cancellationToken);
    }

    public Task<List<CommonCodeDto>> GetAllCodesAsync(string? search = null, CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            var query = _context.CommCds.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(c => c.CdId.ToLower().Contains(s) || c.CdNm.ToLower().Contains(s) || c.GrpCd.ToLower().Contains(s));
            }

            var codes = query
                .OrderBy(c => c.GrpCd)
                .ThenBy(c => c.DispOrd)
                .Select(c => new CommonCodeDto
                {
                    GrpCd = c.GrpCd,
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
                })
                .ToList();

            return codes;
        }, cancellationToken);
    }

    public Task<CommonCodeDto?> GetCodeAsync(string grpCd, string cdId, CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            var code = _context.CommCds.AsNoTracking()
                .FirstOrDefault(c => c.GrpCd == grpCd && c.CdId == cdId);

            if (code == null) return null;

            return new CommonCodeDto
            {
                GrpCd = code.GrpCd,
                CdId = code.CdId,
                CdNm = code.CdNm,
                CdEngNm = code.CdEngNm,
                CdDesc = code.CdDesc,
                Attr1 = code.Attr1,
                Attr2 = code.Attr2,
                Attr3 = code.Attr3,
                DispOrd = code.DispOrd,
                UseYn = code.UseYn,
                RegId = code.RegId,
                RegDt = code.RegDt,
                ModId = code.ModId,
                ModDt = code.ModDt
            };
        }, cancellationToken);
    }

    public Task<CommonCodeDto> CreateCodeAsync(CreateCommonCodeDto dto, string operatorId = "SYSTEM", CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            var grpCd = dto.GrpCd.Trim().ToUpper();
            var cdId = dto.CdId.Trim().ToUpper();

            var groupExists = _context.CommGrps.Any(g => g.GrpCd == grpCd);
            if (!groupExists)
            {
                throw new KeyNotFoundException($"해당 그룹 코드가 존재하지 않습니다: '{grpCd}'");
            }

            var codeExists = _context.CommCds.Any(c => c.GrpCd == grpCd && c.CdId == cdId);
            if (codeExists)
            {
                throw new InvalidOperationException($"해당 그룹에 이미 존재하는 코드입니다: '{cdId}'");
            }

            var entity = new TbCommCd
            {
                GrpCd = grpCd,
                CdId = cdId,
                CdNm = dto.CdNm.Trim(),
                CdEngNm = dto.CdEngNm?.Trim(),
                CdDesc = dto.CdDesc?.Trim(),
                Attr1 = dto.Attr1?.Trim(),
                Attr2 = dto.Attr2?.Trim(),
                Attr3 = dto.Attr3?.Trim(),
                DispOrd = dto.DispOrd,
                UseYn = dto.UseYn,
                RegId = operatorId,
                RegDt = DateTime.Now
            };

            _context.CommCds.Add(entity);
            _context.SaveChanges();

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
        }, cancellationToken);
    }

    public Task<CommonCodeDto> UpdateCodeAsync(string grpCd, string cdId, UpdateCommonCodeDto dto, string operatorId = "SYSTEM", CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            var entity = _context.CommCds.FirstOrDefault(c => c.GrpCd == grpCd && c.CdId == cdId);
            if (entity == null)
            {
                throw new KeyNotFoundException($"코드를 찾을 수 없습니다: '{grpCd} / {cdId}'");
            }

            entity.CdNm = dto.CdNm.Trim();
            entity.CdEngNm = dto.CdEngNm?.Trim();
            entity.CdDesc = dto.CdDesc?.Trim();
            entity.Attr1 = dto.Attr1?.Trim();
            entity.Attr2 = dto.Attr2?.Trim();
            entity.Attr3 = dto.Attr3?.Trim();
            entity.DispOrd = dto.DispOrd;
            entity.UseYn = dto.UseYn;
            entity.ModId = operatorId;
            entity.ModDt = DateTime.Now;

            _context.SaveChanges();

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
        }, cancellationToken);
    }

    public Task<bool> DeleteCodeAsync(string grpCd, string cdId, CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            var entity = _context.CommCds.FirstOrDefault(c => c.GrpCd == grpCd && c.CdId == cdId);
            if (entity == null) return false;

            _context.CommCds.Remove(entity);
            _context.SaveChanges();
            return true;
        }, cancellationToken);
    }
}
