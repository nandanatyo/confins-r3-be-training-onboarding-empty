using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Cust
{
    public class ResListCustObj : BaseResponseObj
    {
        public List<ResCustObj> ListCusts { get; set; }
    }
}
