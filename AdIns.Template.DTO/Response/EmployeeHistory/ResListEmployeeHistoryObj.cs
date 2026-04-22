using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.EmployeeHistory
{
    public class ResListEmployeeHistoryObj : BaseResponseObj
    {
        public List<ResEmployeeHistoryObj> ListEmployeHistory { get; set; }
    }
}
