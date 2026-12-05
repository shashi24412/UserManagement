using System;
namespace FileManagementData;
public class commonUserModel : BaseModel
{
    public int UserId { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public string Role { get; set; }
    public int RoleId { get; set; }
    public int UserRoleId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
}
