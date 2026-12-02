using Microsoft.EntityFrameworkCore;
using Kms.Server.Data;
using Kms.Shared.Models;

namespace Kms.Server.Services;

public interface IKmsDocService
{
    Task<List<KmsDocSummaryDto>> GetDocumentsAsync(long? catId = null, string? docTypeCd = null, string? search = null, CancellationToken cancellationToken = default);
    Task<KmsDocDetailDto?> GetDocumentByIdAsync(long docId, CancellationToken cancellationToken = default);
    Task<List<KmsCategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default);
}

public class KmsDocService : IKmsDocService
{
    private readonly KmsDbContext _context;
    private readonly ILogger<KmsDocService> _logger;

    public KmsDocService(KmsDbContext context, ILogger<KmsDocService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public Task<List<KmsDocSummaryDto>> GetDocumentsAsync(long? catId = null, string? docTypeCd = null, string? search = null, CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            var query = _context.KmsDocs
                .AsNoTracking()
                .Include(d => d.Category)
                .Where(d => d.DelYn != "Y");

            if (catId.HasValue && catId.Value > 0)
            {
                query = query.Where(d => d.CatId == catId.Value);
            }

            if (!string.IsNullOrWhiteSpace(docTypeCd))
            {
                query = query.Where(d => d.DocTypeCd == docTypeCd);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(d => d.Title.ToLower().Contains(s) || (d.Summary != null && d.Summary.ToLower().Contains(s)));
            }

            var docs = query
                .OrderByDescending(d => d.DocId)
                .Select(d => new KmsDocSummaryDto
                {
                    DocId = d.DocId,
                    DocNo = d.DocNo,
                    CatId = d.CatId,
                    CatNm = d.Category != null ? d.Category.CatNm : "",
                    DocTypeCd = d.DocTypeCd,
                    Title = d.Title,
                    Summary = d.Summary,
                    SecGradeCd = d.SecGradeCd,
                    StatusCd = d.StatusCd,
                    VersionNo = d.VersionNo,
                    ViewCnt = d.ViewCnt,
                    LikeCnt = d.LikeCnt,
                    BookmarkCnt = d.BookmarkCnt,
                    WriterId = d.WriterId,
                    RegDt = d.RegDt
                })
                .ToList();

            var userNames = _context.Users.AsNoTracking().ToDictionary(u => u.UserId, u => u.UserNm);
            var typeNames = _context.CommCds.AsNoTracking()
                .Where(c => c.GrpCd == "KMS_DOC_TYPE")
                .ToDictionary(c => c.CdId, c => c.CdNm);

            foreach (var doc in docs)
            {
                if (userNames.TryGetValue(doc.WriterId, out var name))
                {
                    doc.WriterNm = name;
                }
                else
                {
                    doc.WriterNm = doc.WriterId;
                }

                if (typeNames.TryGetValue(doc.DocTypeCd, out var typeNm))
                {
                    doc.DocTypeNm = typeNm;
                }
                else
                {
                    doc.DocTypeNm = doc.DocTypeCd;
                }
            }

            return docs;
        }, cancellationToken);
    }

    public Task<KmsDocDetailDto?> GetDocumentByIdAsync(long docId, CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            var doc = _context.KmsDocs
                .Include(d => d.Category)
                .FirstOrDefault(d => d.DocId == docId && d.DelYn != "Y");

            if (doc == null) return null;

            doc.ViewCnt += 1;
            _context.SaveChanges();

            var userNames = _context.Users.AsNoTracking().ToDictionary(u => u.UserId, u => u.UserNm);
            var typeNames = _context.CommCds.AsNoTracking()
                .Where(c => c.GrpCd == "KMS_DOC_TYPE")
                .ToDictionary(c => c.CdId, c => c.CdNm);

            string writerNm = userNames.TryGetValue(doc.WriterId, out var wNm) ? wNm : doc.WriterId;
            string? approverNm = doc.ApproverId != null && userNames.TryGetValue(doc.ApproverId, out var aNm) ? aNm : doc.ApproverId;
            string typeNm = typeNames.TryGetValue(doc.DocTypeCd, out var tNm) ? tNm : doc.DocTypeCd;

            return new KmsDocDetailDto
            {
                DocId = doc.DocId,
                DocNo = doc.DocNo,
                CatId = doc.CatId,
                CatNm = doc.Category?.CatNm ?? "",
                DocTypeCd = doc.DocTypeCd,
                DocTypeNm = typeNm,
                Title = doc.Title,
                Summary = doc.Summary,
                Content = doc.Content,
                SecGradeCd = doc.SecGradeCd,
                StatusCd = doc.StatusCd,
                VersionNo = doc.VersionNo,
                ViewCnt = doc.ViewCnt,
                LikeCnt = doc.LikeCnt,
                BookmarkCnt = doc.BookmarkCnt,
                WriterId = doc.WriterId,
                WriterNm = writerNm,
                WriterDeptId = doc.WriterDeptId,
                ApproverId = doc.ApproverId,
                ApproverNm = approverNm,
                ApproveDt = doc.ApproveDt,
                ApproveComment = doc.ApproveComment,
                RegDt = doc.RegDt
            };
        }, cancellationToken);
    }

    public Task<List<KmsCategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return Task.Run(() =>
        {
            var categories = _context.KmsCategories
                .AsNoTracking()
                .Where(c => c.UseYn == "Y")
                .OrderBy(c => c.DispOrd)
                .Select(c => new KmsCategoryDto
                {
                    CatId = c.CatId,
                    CatNm = c.CatNm,
                    UpperCatId = c.UpperCatId,
                    CatLvl = c.CatLvl,
                    DispOrd = c.DispOrd,
                    UseYn = c.UseYn,
                    DocCount = c.Documents.Count(d => d.DelYn != "Y")
                })
                .ToList();

            return categories;
        }, cancellationToken);
    }
}
