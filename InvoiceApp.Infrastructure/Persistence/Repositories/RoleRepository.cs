using InvoiceApp.Application.Commons.Interface;
using InvoiceApp.Domain.Commons.Models;
using InvoiceApp.Domain.Users;

namespace InvoiceApp.Infrastructure.Persistence.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly InMemoryDbContext _context;

    // private readonly ICacheService _cache;
    // private static readonly string CacheKey = "products_cache";
    // private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(30);

    public RoleRepository(InMemoryDbContext context)
    {
        _context = context;
        // _cache = cache;
    }

    public Task<List<Role>> GetAllAsync()
    {
        return Task.FromResult(_context.Roles);
    }

    public async Task<PagedList<Role>> GetAllAsync(int page, int pageSize, string? searchTerm)
    {
        var roleQuery = _context.Roles.AsQueryable();

        if (!string.IsNullOrEmpty(searchTerm))
        {
            searchTerm = searchTerm.ToLower();
            roleQuery = roleQuery.Where(i =>
                i.RoleName.ToLower().Contains(searchTerm) ||
                (i.Description != null && i.Description.ToLower().Contains(searchTerm))
            );
        }

        return await PagedList<Role>.CreateAsync(roleQuery, page, pageSize);
    }

    public Task<Role?> GetByIdAsync(RoleId id)
    {
        var role = _context.Roles.FirstOrDefault(i => i.Id == id);
        return Task.FromResult(role);
    }
}