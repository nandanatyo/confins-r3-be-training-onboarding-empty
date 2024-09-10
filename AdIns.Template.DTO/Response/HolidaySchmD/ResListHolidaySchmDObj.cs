using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.CustomObj;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.HolidaySchmD
{
    public class ResListHolidaySchmDObj : BaseResponseObj
    {
        public long HolidaySchmHId { get; set; }
        public List<ListHolidaySchmDObj> ListHolidayDs { get; set; }
    }
}
