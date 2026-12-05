using System;
namespace FileManagementBusiness;
public class UserViewModel : BaseViewModel
{
    public string UserName { get; set; }
    public string Password { get; set; }
    public string Role { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
}
public class UserFilters
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}
public class UserValidateViewModel
{
    public int UserId { get; set; }
    public string token { get; set; }
    public string UserImage { get; set; }
    public string UserName { get; set; }

}


