using AdIns.DataModel.Base;
using System.Collections.Generic;

namespace AdIns.Template.DTO.Response.Cust
{
    public class ResListCustAndCustAddrObj : BaseResponseObj
    {
        public List<ResCustAndCustAddrObj> ListCustAndCustAddrObj { get; set; }
    }
}