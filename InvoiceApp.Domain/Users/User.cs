using InvoiceApp.Domain.Commons.Models;

namespace InvoiceApp.Domain.Users;

public class User : BaseEntity<UserId>
{
    public string Username { get; private set; }
    public string PasswordHash { get; private set; }  // Use hash, not plain text!
    public RoleId RoleId { get; private set; } 

    public User(
        UserId id,
        string username,
        string passwordHash,
        RoleId roleId, 
        DateTime? createdDate,
        DateTime? updatedDate
    ) : base(id, createdDate, updatedDate)
    {
        Username = username;
        PasswordHash = passwordHash;
        RoleId = roleId;
    }
    
    public static User Create(string username, string passwordHash, RoleId roleId)
    {
        ArgumentNullException.ThrowIfNull(roleId);
        
        return new (
            UserId.New(),
            username,
            passwordHash,
            roleId,
            DateTime.UtcNow,
            DateTime.UtcNow
        );
    }

    public void AssignRole(RoleId newRoleId)
    {
        ArgumentNullException.ThrowIfNull(newRoleId);
        
        RoleId = newRoleId;
        UpdatedDate = DateTime.UtcNow;
    }

    // public bool VerifyPassword(string password)
    // {
    //     return PasswordHash == BCrypt.Net.BCrypt.HashPassword(password); // or compare using HashPassword + Verify
    // }
}
