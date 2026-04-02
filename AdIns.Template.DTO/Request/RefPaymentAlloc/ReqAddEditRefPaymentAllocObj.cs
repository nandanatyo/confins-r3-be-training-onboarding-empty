using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DTO.Request.RefPaymentAlloc
{
    public class ReqAddEditRefPaymentAllocObj : BaseRequestObj
    {
        public long? RefPaymentAllocId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Allocation Code cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Allocation Code cannot be empty")]
        public string PaymentAllocCode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Allocation Name cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Allocation Name cannot be empty")]
        public string PaymentAllocationName { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "Base COA cannot be more than {1} characters")]
        [AllowNull]
        public string? BaseCoa { get; set; }

        [DataType(DataType.Text)]
        [StringLength(1, ErrorMessage = "Payment Receive Status cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Payment Receive Status cannot be empty")]
        public string IsPaymentReceive { get; set; }

        [DataType(DataType.Text)]
        [StringLength(1, ErrorMessage = "Petty Cash Status cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Petty Cash Status cannot be empty")]
        public string IsPettyCash { get; set; }

        [DataType(DataType.Text)]
        [StringLength(1, ErrorMessage = "Active Status cannot be more than {1} characters")]
        [AllowNull]
        public string? IsActive { get; set; }
    }
}
