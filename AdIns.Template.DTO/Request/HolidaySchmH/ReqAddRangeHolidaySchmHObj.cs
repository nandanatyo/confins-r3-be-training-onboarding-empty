using AdIns.DataModel;
using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.CustomObj;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.HolidaySchmH
{
    public class ReqAddRangeHolidaySchmHObj : BaseRequestObj
    {
        public List<ListHolidaySchmHObj> ListHolidayHs { get; set; }
    }
}
