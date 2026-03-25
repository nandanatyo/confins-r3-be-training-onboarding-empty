using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Res.EmployeeFamily
{
    public class ResListEmployeeFamilyObj : BaseResponseObj
    {
        public List<ResEmployeeFamilyObj> ListEmployeeFamilyObj { get; set; }
    }
}
