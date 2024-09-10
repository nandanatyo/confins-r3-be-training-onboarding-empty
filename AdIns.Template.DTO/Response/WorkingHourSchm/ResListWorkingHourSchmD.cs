using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.CustomObj;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.WorkingHourSchm
{
    public class ResListWorkingHourSchmD : BaseResponseObj
    {
        public long WorkingHourSchmHId { get; set; }
        public List<ListWorkingHourSchmDObj> listWorkingHourSchmDs {  get; set; }
    }
}
