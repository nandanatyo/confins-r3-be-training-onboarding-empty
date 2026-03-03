using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RefAddr
{
    public class ReqAddRefAddrObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(20, ErrorMessage = "Ref address code cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Ref address code cannot be empty")]

        public string RefAddrCode { get; set; }

        [StringLength(100, ErrorMessage = "Ref address name cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Ref address name cannot be empty")]
        public string RefAddrName { get; set; }
    }
}
