namespace SocialDBViewer.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using SocialDBViewer.Application.Interfaces;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly SocialDbContext _context;

    public UnitOfWork(SocialDbContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return _context.SaveChangesAsync(ct);
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
