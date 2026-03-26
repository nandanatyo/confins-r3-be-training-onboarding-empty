using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.EmployeeFamily
{
    public class ReqListEmployeeFamilyObj : BaseRequestObj
    {
        public List<ReqEmployeeFamilyObj> ListEmployeeFamilyObj { get; set; }
    }
}