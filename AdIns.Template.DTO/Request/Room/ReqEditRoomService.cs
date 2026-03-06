using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request
{
    public class ReqEditRoomServiceObj : BaseRequestObj
    {
        [Required(ErrorMessage = "Service Id cannot be empty")]
        [Range(1, long.MaxValue, ErrorMessage = "Service Id must be greater than 0")]
        public long ServiceId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Service Description cannot be more than {1}")]
        [Required(AllowEmptyStrings = true)]
        public string ServiceDescr { get; set; }

        [Required(ErrorMessage = "Service Price cannot be empty")]
        [Range(0.01, double.MaxValue, ErrorMessage = "ServicePrice must be greater than 0")]
        public decimal ServicePrice { get; set; }

        [Required(ErrorMessage = "Service Date cannot be empty")]
        [DataType(DataType.DateTime)]
        public DateTime ServiceDt { get; set; }
    }
}
