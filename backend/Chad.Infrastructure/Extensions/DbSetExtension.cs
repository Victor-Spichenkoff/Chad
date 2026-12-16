using Chad.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chad.Infrastructure.Extensions;


public static class DbSetExtensions
{
    public static async Task<T?> GetByIdAsync<T>(this DbSet<T> set, Guid id, CancellationToken ct = default)
        where T : BaseEntity
        => await set.FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted, ct);

    public static async Task<bool> SoftDeleteAsync<T>(this DbContext context, T entity, CancellationToken ct = default) where T : BaseEntity
    {
        // a entidade já vem rastreada, não precisa do update
        entity.Delete();// BaseEntity cuida do softDelete

        var result = await context.SaveChangesAsync(ct);
        return result > 0;
    }

    public static async Task<T> CreateAsync<T>(this DbContext context, T entity, CancellationToken ct = default)
        where T : BaseEntity
    {
        var result = context.Add(entity);
        await context.SaveChangesAsync(ct);
        return result.Entity;
    }

    // No geral, as entidades já vem tracked, então não precisaria do Update
    // Isso é mais garantia, e.g. para coisas montadas a parte
    public static async Task<T> UpdateAsync<T>(this DbContext context, T entity, CancellationToken ct = default)
        where T : BaseEntity
    {
        entity.MarkUpdatedToNow();
        var result = context.Update(entity);
        await context.SaveChangesAsync(ct);
        return result.Entity;
    }
}
