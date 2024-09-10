using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.CustomObj;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.HolidaySchmH
{
    public class ReqDeleteRangeHolidaySchmHObj: BaseRequestObj
    {
        public List<ListHolidaySchmCodeObj> ListHolidayCodes {  get; set; }
    }
}
