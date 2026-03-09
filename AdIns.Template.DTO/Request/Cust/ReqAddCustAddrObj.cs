using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Cust
{
    public class ReqAddCustAddrObj : BaseRequestObj
    {
        public string Address { get; set; }
        public long refAddrId { get; set; }

    }
}
