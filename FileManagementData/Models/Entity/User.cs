

using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FileManagementData;

[Table("User")]
public class User : BaseModel
{
    [Required] public string UserName { get; set; }
    [Required] public string Password { get; set; }
    // [Required] public string Role { get; set; }
    [Required] public string FirstName { get; set; }
    [Required] public string LastName { get; set; }
}
