using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Res.Employee
{
    public class ResListEmployeeObj : BaseResponseObj
    {
        public List<ResEmployeeObj> ListEmployeeObj { get; set; }
    }
}
