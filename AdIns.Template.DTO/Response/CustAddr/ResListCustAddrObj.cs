using AdIns.DataModel.Base;
using AdIns.Foundation.DTO.Response.CustAddr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.CustAddr
{
    public class ResListCustAddrObj : BaseResponseObj
    {
        public List<CustAddrObj> ListCustAddr { get; set; }
    }
}
