using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.CustomObj
{
    public class OrderDObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Id cannot be empty")]
        [AllowNull]
        public long OrderHId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Id cannot be empty")]
        [AllowNull]
        public long ProductId { get; set; }
        [AllowNull]
        public int Qty { get; set; }
        [AllowNull]
        public decimal Subtotal { get; set; }

    }
}
