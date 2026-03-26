using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Employee
{
    public class ResListEmployeeForOfficeObj : BaseResponseObj
    {
        public List<ResEmployeeForOfficeObj> ListEmployeeForOfficeObj { get; set; }
    }
}
