namespace InvoiceApp.Application.DTOs;

public class UserDTO
{
  public Guid Id { get; set; }
  public string UserName { get; set; } = "";
  public string RoleName { get; set; } = "";
  public DateTime? CreatedDate { get; set; }
  public DateTime? UpdatedDate { get; set; }
}
