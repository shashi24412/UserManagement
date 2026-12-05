
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FileManagementData;

[Table("RoleMaster")]
public class RoleMaster : BaseModel
{
    [Required] public string Description { get; set; }
}
