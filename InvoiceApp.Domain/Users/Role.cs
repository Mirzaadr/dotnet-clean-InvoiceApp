using InvoiceApp.Domain.Commons.Models;

namespace InvoiceApp.Domain.Users;

public class Role : BaseEntity<RoleId>
{
  public string RoleName { get; private set; }
  public string Description { get; private set; }

  public Role(
      RoleId id,
      string roleName,
      string description,
      DateTime? createdDate,
      DateTime? updatedDate
  ) : base(id, createdDate, updatedDate)
  {
    RoleName = roleName;
    Description = description;
  }

  public static Role Create(string rolename, string? description)
    {
        return new (
            RoleId.New(),
            rolename,
            description ?? string.Empty,
            DateTime.UtcNow,
            DateTime.UtcNow
        );
    }
}