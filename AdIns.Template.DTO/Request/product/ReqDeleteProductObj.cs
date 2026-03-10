using AdIns.DataModel.Base;
using System.ComponentModel.DataAnnotations;

public class ReqDeleteProductObj : BaseRequestObj
{
    [Required]
    public long ProductId { get; set; }
}