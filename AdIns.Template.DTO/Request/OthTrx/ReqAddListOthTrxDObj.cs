using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.OthTrx
{
    public class ReqAddListOthTrxDObj: BaseRequestObj
    {
        public long OthTrxHId { get; set; }
        public string OthTrxTypeCode { get; set; }
        public decimal OthTrxAmt { get; set; }
        public long OfficeBankAccId { get; set; }
        public List<ReqAddOthTrxDObj> ListOthTrxD {  get; set; }
    }
}
