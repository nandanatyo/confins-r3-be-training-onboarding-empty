using AdIns.DataModel.Base;
using AdIns.Foundation.DTO.Response.CustAddr;
using AdIns.Template.DataModel.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Cust
{
    public class ResListCustAndCustAddrObj : BaseResponseObj
    {
        public List<ResCustAndCustAddrObj> ListCustAndCustAddrObj {  get; set; }
    }
}
