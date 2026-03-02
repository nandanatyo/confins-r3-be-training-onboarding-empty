using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.CustAddr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Cust
{
    public class ReqListCustAddrObj : BaseRequestObj
    {
        public List<ReqCustAddrObj> ListCustAddr { get; set; }
    }
}
