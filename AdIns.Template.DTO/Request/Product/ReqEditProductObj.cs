using AdIns.DataModel.Base;
using System.ComponentModel.DataAnnotations;

public class ReqEditProductObj : BaseRequestObj
{
    [Required]
    public long ProductId { get; set; }

    [Required]
    [StringLength(20)]
    public string ProductCode { get; set; }

    [Required]
    [StringLength(100)]
    public string ProductName { get; set; }

    [Required]
    public int Stock { get; set; }

    [Required]
    public decimal Price { get; set; }

    [Required]
    public long CategoryId { get; set; }
}