using AdIns.DataModel.Base;
using DocumentFormat.OpenXml.Office2010.Excel;
using Google.Protobuf.WellKnownTypes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.CustAddr
{
    public class ReqCustAddrObj
    {
        public long CustId { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Id cannot be empty!")]
        public long RefAddrId { get; set; }
        public long RefAddrCode { get; set; }

        [DataType(DataType.Text)]
        public string Address { get; set; }

    }
}
