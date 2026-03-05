using AdIns.DataModel.Base;
using AdIns.Foundation.DTO.Response.DMS.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Cust
{
    public class ResCustListObj : BaseResponseObj
    {
        public List<ResCustByCustIdObj> ListCustObj { get; set; }
    }
}
