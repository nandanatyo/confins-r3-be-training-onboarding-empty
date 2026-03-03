using AdIns.DataModel.Base;
using DocumentFormat.OpenXml.Office2010.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Guest
{
    public class ReqDeleteGuestObj : BaseRequestObj
    {
        public long GuestId { get; set; }

        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Id cannot be empty")]
        [StringLength(15, ErrorMessage = "Id cannot be more than 15 words")]
        public string IdNo { get; set; }
    }
}
