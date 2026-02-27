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
        [Required(AllowEmptyStrings = false, ErrorMessage = "Name cannot be empty."),
            StringLength(100, ErrorMessage = "Name cannot be more than {1}.")]

        public string RefAddrCode { get; set; }
        public string RefAddrName { get; set; }
    }
}
