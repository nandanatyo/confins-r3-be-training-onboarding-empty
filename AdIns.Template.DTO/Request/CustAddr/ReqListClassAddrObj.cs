using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.CustAddr
{
    public class ReqListClassAddrObj : BaseRequestObj
    {
        public List<ReqCustAddrObj> ListCustAddr {  get; set; }
    }
}
