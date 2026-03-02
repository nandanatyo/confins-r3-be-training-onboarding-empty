using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Order
{
    public class ReqAddOrder : BaseRequestObj
    {
        public long CustId { get; set; }

        public ReqListAddOrderDObj listOrderD {  get; set; }
    }
}
