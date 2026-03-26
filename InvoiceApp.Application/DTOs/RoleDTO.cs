namespace InvoiceApp.Application.DTOs;

public class RoleDTO
{
  public int Id { get; set; }
  public string RoleName { get; set; } = "";
  public string? Description { get; set; } = "";
  public DateTime? CreatedDate { get; set; }
  public DateTime? UpdatedDate { get; set; }
}
