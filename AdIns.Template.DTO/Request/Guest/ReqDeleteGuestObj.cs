using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Guest
{
    public class ReqDeleteGuestObj : BaseRequestObj
    {
        public string IdNo { get; set; }
    }
}
