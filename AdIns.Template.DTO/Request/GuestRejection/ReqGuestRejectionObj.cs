using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DTO.Request.GuestRejection
{
    public class ReqGuestRejectionObj : BaseRequestObj
    {
        [Required(ErrorMessage = "Guest ID cannot be empty")]
        public long GuestId { get; set; }

        [AllowNull]
        public string RejectReason { get; set; }
    }
}
