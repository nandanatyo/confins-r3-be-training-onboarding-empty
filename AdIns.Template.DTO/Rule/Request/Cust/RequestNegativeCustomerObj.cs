using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Rule.Request.Cust
{
    public class RequestNegativeCustomerObj : BaseRequestObj
    {
        public string Gender { get; set; }
        public string IdNo { get; set; }
    }
}
