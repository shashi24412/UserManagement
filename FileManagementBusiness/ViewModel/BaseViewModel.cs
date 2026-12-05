using System;
namespace FileManagementBusiness;
public class BaseViewModel
{
    public int Id { get; set; }
    public Int16 Active { get; set; }
    public int EnteredBy { get; set; }
    public int ModifiedBy { get; set; }
    public DateTime EnteredDate { get; set; }
    public string ModifiedByName { get; set; }
    public string EnteredByName { get; set; }
}
