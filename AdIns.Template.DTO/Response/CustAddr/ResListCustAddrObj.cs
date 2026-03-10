using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.CustAddr
{
    public class ResListCustAddrObj : BaseResponseObj
    {
        public List<ResCustAddrObj> ListCustAddrs { get; set; }
    }
}
