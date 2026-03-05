using ICSharpCode.SharpZipLib.Zip;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.CustAddr
{
    public class ResCustAddrObj
    {
        public long CustId { get; set; }
        public long RefAddrId { get; set; }
        public string Address { get; set; }
        public string RefAddrCode { get; set; }
    }
}
