using AdIns.DataModel.Base;
using Org.BouncyCastle.Bcpg.OpenPgp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Pkcs;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Order
{
    public class ReqAddOrderHAndOrderDObj : BaseRequestObj 
    {
        public string OrderNo { get; set; }
        public DateTime OrderDt { get; set; }
        public string IdNo { get; set; }
        public string OrderStat { get; set; }

        public string Notes { get; set; }

        public List<ReqAddOrderDObj> ListAddOrderDObj { get; set; }

    }
}
