using AdIns.DataModel.Base;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

public class ReqAddShippingObj : BaseRequestObj
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Id cannot be empty")]
    [AllowNull]
    public long OrderHId { get; set; }

    public string CustFullName { get; set; }
    public string ShippingStat { get; set; }
}