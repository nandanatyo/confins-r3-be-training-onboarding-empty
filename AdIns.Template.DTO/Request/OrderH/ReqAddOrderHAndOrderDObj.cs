using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.OrderD;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.OrderH
{
    public class ReqAddOrderHAndOrderDObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Customer ID cannot be empty")]
        public long CustId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Total amount cannot be empty")]
        public decimal TotalAmout { get; set; }

        [DataType(DataType.Date)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Date cannot be empty")]
        public DateTime OrderDate { get; set; }

        public ReqListOrderDObj orderD { get; set; }
    }
}
