using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.EmployeeFamily;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.EmployeeFamily
{
    public class ReqListEmployeeFamilyObj : BaseResponseObj
    {
        public List<ReqEmployeeFamilyObj> ListEmployeeFamily { get; set; }
    }
}
