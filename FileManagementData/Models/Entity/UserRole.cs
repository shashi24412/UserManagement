
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FileManagementData;

[Table("UserRole")]
public class UserRole : BaseModel
{
    [Required] public int UserId { get; set; }
    [Required] public int RoleId { get; set; }

}
