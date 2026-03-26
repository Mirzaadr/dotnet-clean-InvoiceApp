using InvoiceApp.Domain.Commons.Models;

namespace InvoiceApp.Domain.Users;

public interface IRoleRepository
{
    Task<Role?> GetByIdAsync(RoleId id);
    Task<List<Role>> GetAllAsync();
    Task<PagedList<Role>> GetAllAsync(int page, int pageSize, string? searchTerm);
}