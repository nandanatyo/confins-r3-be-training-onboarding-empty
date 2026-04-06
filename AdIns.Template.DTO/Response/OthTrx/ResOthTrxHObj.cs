using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.OthTrx
{
    public class ResOthTrxHObj: BaseRequestObj
    {
        public long OthTrxHId { get; set; }
        public string OthTrxTypeCode { get; set; }
        public string OthTrxTypeName { get; set; }
        public string RefWopCode { get; set; }
        public long OfficeBankAccId { get; set; }
        public string OfficeBankAccName { get; set; }
        public decimal OthTrxAmt { get; set; }
        public DateTime ValueDate { get; set; }
        public string RefNo { get; set; }
        public string? Notes { get; set; }

    }
}
