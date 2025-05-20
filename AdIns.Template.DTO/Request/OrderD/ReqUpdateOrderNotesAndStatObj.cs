using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.OrderD
{
    public class ReqUpdateOrderNotesAndStatObj : BaseRequestObj
    {
        public long OrderHId { get; set; }
        [AllowNull]
        public string OrderStat { get; set; }
        [AllowNull]
        public string Notes { get; set; }

    }
}
