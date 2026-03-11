using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Responses.Guest
{
    public class ResListGuestObj:BaseResponseObj
    {
        public List<ResGuestObj> ListGuestObj { get; set; }
    }
}
