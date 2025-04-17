using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Cust
{
    public class ResCheckIdNoObj : BaseResponseObj
    {
        public bool IsValid { get; set; } = false;
        public string OrderStat { get; set; } = "";
        public string Notes { get; set; } = "";
    }
}
