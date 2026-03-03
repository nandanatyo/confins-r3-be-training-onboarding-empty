using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.RefAddr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Cust
{
    public class ResCustDetailObj : BaseResponseObj
    {
        public long CustId { get; set; }
        public string CustName { get; set; }
        public string IdentityTypeName { get; set; }
        public string IdNo { get; set; }
        public bool IsMarried { get; set; }
        public List<ResRefAddrObj> Addresses { get; set; }
    }
}
