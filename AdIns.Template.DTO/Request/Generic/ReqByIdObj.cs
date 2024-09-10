using AdIns.DataModel.Base;
using System.ComponentModel.DataAnnotations;

namespace AdIns.Template.DTO.Request.Generic
{
    public class ReqByIdObj : BaseRequestObj
    {
        [Range(1, long.MaxValue, ErrorMessage = "The Field {0} must be greater than {1}")]
        public long Id { get; set; }
    }
}
