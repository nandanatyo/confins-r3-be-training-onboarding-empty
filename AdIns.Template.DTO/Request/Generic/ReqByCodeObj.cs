using AdIns.DataModel.Base;
using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DTO.Request.Generic
{
    public class ReqByCodeObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Code cannot be null")]
        [StringLength(50, ErrorMessage = "Code cannot be more than {1}")]
        public string Code { get; set; }
    }
}
