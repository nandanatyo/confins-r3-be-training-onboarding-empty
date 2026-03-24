using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.EmployeeFamily
{
    public class ResListEmployeFamilyObj : BaseResponseObj
    {
        public List<ResEmployeeFamilyObj> ListEmployeeFamily { get; set; }
    }
}
