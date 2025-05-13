using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DTO.Request.Reseller
{
    public class ReqAddResellerObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Id cannot be empty")]
        public long CustId { get; set; }
        [AllowNull]
        public bool IsKtp { get; set; }
        [AllowNull]
        public bool IsKk { get; set; }
        [AllowNull]
        public bool IsSim { get; set; }

    }
}
