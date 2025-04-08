using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.GuestDocumentCheckLog
{
    public class ReqGuestDocumentCheckLogObj : BaseRequestObj
    {
        [Required(ErrorMessage = "Guest ID cannot be empty")]
        public long GuestId { get; set; }

        public string IdNo { get; set; }

        //[DataType(DataType.Text)]
        //[StringLength(50, ErrorMessage = "DocumentType cannot be more than {1}")]
        //[Required(AllowEmptyStrings = false, ErrorMessage = "DocumentType cannot be empty")]
        //public string DocumentType { get; set; }
        public bool IsValid { get; set; }
    }
}
