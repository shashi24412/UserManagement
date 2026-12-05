using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FileManagementData;
public class BaseModel
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    [DefaultValue(1)] public Int16 Active { get; set; }
    [Required] public int EnteredBy { get; set; }
    public int ModifiedBy { get; set; }
    public DateTime EnteredDate { get; set; }
    public string ModifiedByName { get; set; }
    [Required] public string EnteredByName { get; set; }
}
