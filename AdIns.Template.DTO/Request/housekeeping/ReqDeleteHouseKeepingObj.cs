using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.housekeeping
{
    public class ReqDeleteHouseKeepingObj : BaseRequestObj
    {
        public string ReservationIdNo { get; set; }
    }
}
