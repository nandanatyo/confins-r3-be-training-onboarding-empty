using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.CustomObj
{
    public class CustAddrObj
    {
        public long CustAddrId { get; set; }
        public long CustId { get; set; }
        public long RefAddrId { get; set; }
        public string Address { get; set; }
    }
}
