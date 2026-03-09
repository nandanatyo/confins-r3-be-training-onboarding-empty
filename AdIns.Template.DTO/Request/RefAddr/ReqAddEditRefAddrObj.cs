using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RefAddr
{
    public class ReqAddEditRefAddrObj : BaseRequestObj
    {
        [Required(ErrorMessage ="RefAddr Id cannot be empty")]
        public long RefAddrId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(10,ErrorMessage ="RefAddr Code cannot be more than 10")]
        [Required(AllowEmptyStrings =false,ErrorMessage ="RefAddr Code cannot be empty")]
        public string RefAddrCode { get; set; }

        [DataType(DataType.Text)]
        [StringLength(50, ErrorMessage = "RefAddr Name cannot be more than 50")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "RefAddr nAME cannot be empty")]
        public string RefAddrName { get; set; }
    }
}
