using HIMS.Core.Domain.Grid;
using HIMS.Data;
using HIMS.Data.DTO.DocumentManagement;
using HIMS.Data.Extensions;
using HIMS.Data.Models;
using LinqToDB;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Data;
using HIMS.Core.Infrastructure;
using System.Text.Json;

namespace HIMS.Services.DocumentManagement
{
    public class DocumentCategoryService : IDocumentCategoryService
    {
        private readonly HIMSDbContext _context;

        public DocumentCategoryService(HIMSDbContext context)
        {
            _context = context;
        }
        public virtual async Task<IPagedList<DocumentCategory>> GetAllPagedAsync(GridRequestModel objGrid, IQueryable<DocumentCategory> query = null, Func<IQueryable<DocumentCategory>, IQueryable<DocumentCategory>> func = null)
        {
            query ??= _context.DocumentCategories.AsQueryable();

            query = func != null ? func(query) : query;
            return await query.BuildPredicate(objGrid);
        }
        public async Task<DocumentCategory?> GetById(Expression<Func<DocumentCategory, bool>> predicateToGetId, params string[] includes)
        {
            var query = ApplyIncludes(_context.DocumentCategories, includes);
            return await query.FirstOrDefaultAsync(predicateToGetId);
        }
        public async Task<DocumentCategory> Add(DocumentCategory entity, int UserId, string Username, params Expression<Func<DocumentCategory, object>>[] references)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            if (entity.ParentId > 0 && await DocumentCategoryLock.LockAsync(_context, entity.ParentId.Value) != true)
                throw new ArgumentException("Parent category is invalid.");
            if (entity.ParentId == 0) entity.ParentId = null;
            _context.DocumentCategories.Add(entity);
            await LoadReferences(entity, references);
            await _context.SaveChangesAsync(UserId, Username);
            _context.DocumentAuditLogs.Add(new DocumentAuditLog
            {
                CategoryId = entity.Id,
                Action = "FolderCreated",
                FileName = entity.DocCategory,
                Details = JsonSerializer.Serialize(new { ParentId = entity.ParentId, Icon = entity.Icon, Color = entity.Color }),
                ActionById = UserId,
                ActionByName = Username,
                ActionDate = AppTime.Now
            });
            await _context.SaveChangesAsync(UserId, Username);
            await transaction.CommitAsync();
            return entity;
        }
        public async Task<DocumentCategory> Update(DocumentCategory entity, int UserId, string Username, string[]? ignoreColumns = null)
        {
            _context.Entry(entity).Property(x => x.DocCategory).IsModified = true;
            _context.Entry(entity).Property(x => x.Icon).IsModified = true;
            _context.Entry(entity).Property(x => x.Color).IsModified = true;
            _context.Entry(entity).Property(x => x.SortOrder).IsModified = true;
            if ((ignoreColumns?.Length ?? 0) > 0)
            {
                foreach (var column in ignoreColumns)
                {
                    _context.Entry(entity).Property(column).IsModified = false;
                }
            }
            await _context.SaveChangesAsync(UserId, Username);
            _context.DocumentAuditLogs.Add(new DocumentAuditLog
            {
                CategoryId = entity.Id,
                Action = "FolderUpdated",
                FileName = entity.DocCategory,
                Details = JsonSerializer.Serialize(new { ParentId = entity.ParentId, Icon = entity.Icon, Color = entity.Color, SortOrder = entity.SortOrder }),
                ActionById = UserId,
                ActionByName = Username,
                ActionDate = AppTime.Now
            });
            await _context.SaveChangesAsync(UserId, Username);
            return entity;

        }
        public async Task<bool> SoftDelete(DocumentCategory entity, int UserId, string Username)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync(UserId, Username, true);
            return true;
        }
        public async Task<CategoryDeleteResult> DeleteIfEmpty(long id, int userId, string userName)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            if (await DocumentCategoryLock.LockAsync(_context, id, true) == null)
                return CategoryDeleteResult.NotFound;
            if (await _context.DocumentCategories.AnyAsync(c => c.ParentId == id && !c.IsDeleted) ||
                await _context.DocumentFiles.AnyAsync(d => d.DocCatId == id && !d.IsDeleted))
                return CategoryDeleteResult.NotEmpty;
            var category = await _context.DocumentCategories.FirstAsync(c => c.Id == id && !c.IsDeleted);
            category.IsDeleted = true;
            await _context.SaveChangesAsync(userId, userName, true);
            _context.DocumentAuditLogs.Add(new DocumentAuditLog
            {
                CategoryId = id,
                Action = "FolderDeleted",
                FileName = category.DocCategory,
                Details = JsonSerializer.Serialize(new { ParentId = category.ParentId }),
                ActionById = userId,
                ActionByName = userName,
                ActionDate = AppTime.Now
            });
            await _context.SaveChangesAsync(userId, userName, true);
            await transaction.CommitAsync();
            return CategoryDeleteResult.Deleted;
        }
        private async Task LoadReferences(DocumentCategory entity, IEnumerable<Expression<Func<DocumentCategory, object>>> references)
        {
            foreach (var reference in references)
            {
                await _context.Entry(entity).Reference(reference!).LoadAsync();
            }
        }
        private static IQueryable<DocumentCategory> ApplyIncludes(IQueryable<DocumentCategory> query, IEnumerable<string> includes)
        {
            return includes.Aggregate(query, (current, include) => current.Include(include));
        }
        public async Task<List<DocumentCategoryDto>> GetTreeAsync(int Id)
        {
            var list = await _context.DocumentCategories.Where(x => x.IsActive && !x.IsDeleted).OrderBy(x => x.SortOrder == null).ThenBy(x => x.SortOrder).ThenBy(x => x.DocCategory).Select(x => new DocumentCategoryDto
            {
                Id = x.Id,
                ParentId = x.ParentId,
                DocCategory = x.DocCategory,
                Icon = x.Icon,
                Color = x.Color,
                DocumentCount = Id > 0 ? _context.DocumentFiles.Count(c => c.AdmissionId == Id && c.DocCatId == x.Id && !c.IsDeleted) : 0
            }).AsNoTracking().ToListAsync();
            return BuildTree(list);
        }

        public async Task<List<DocumentCategoryDto>> GetChildrenAsync(long parentId, long admissionId)
        {
            return await _context.DocumentCategories.AsNoTracking()
                .Where(c => c.IsActive && !c.IsDeleted &&
                    (parentId == 0 ? c.ParentId == null || c.ParentId == 0 : c.ParentId == parentId))
                .OrderBy(c => c.SortOrder == null).ThenBy(c => c.SortOrder).ThenBy(c => c.DocCategory)
                .Select(c => new DocumentCategoryDto
                {
                    Id = c.Id, ParentId = c.ParentId, DocCategory = c.DocCategory,
                    Icon = c.Icon, Color = c.Color, SortOrder = c.SortOrder,
                    HasChildren = _context.DocumentCategories.Any(child => child.ParentId == c.Id && child.IsActive && !child.IsDeleted),
                    DocumentCount = 0
                }).ToListAsync();
        }

        private static List<DocumentCategoryDto> BuildTree(List<DocumentCategoryDto> source)
        {
            var lookup = source.ToDictionary(x => x.Id);
            var roots = new List<DocumentCategoryDto>();
            foreach (var item in source)
            {
                if (item.ParentId == null)
                {
                    roots.Add(item);
                }
                else if (lookup.ContainsKey(item.ParentId.Value))
                {
                    lookup[item.ParentId.Value].Children.Add(item);
                }
            }
            return roots;
        }
    }
}
