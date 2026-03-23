using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.Employee
{
    public class ResListEmployeeByOfficeIdObj: BaseResponseObj
    {
        public List<ResEmployeeByOfficeIdObj> ListEmployee { get; set; }
    }
}
