using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DTO.Request.Cust
{
    public class ReqCheckIdNoObj : BaseRequestObj
    {
        public long CustId { get; set; }
    }
}
