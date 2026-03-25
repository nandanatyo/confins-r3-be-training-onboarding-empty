using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Res.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Res.Office
{
    public class ResListEmployeeByOfficeObj
    {
        public long OfficeId { get; set; }
        public List<ResEmployeeObj> ListEmployeeByOfficeObj { get; set; }
    }
}
