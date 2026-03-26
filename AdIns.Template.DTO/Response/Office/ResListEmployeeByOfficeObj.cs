using AdIns.Template.DTO.Response.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Office
{
    public class ResListEmployeeByOfficeObj
    {
        public long OfficeId { get; set; }
        public List<ResEmployeeObj> ListEmployeeByOfficeObj { get; set; }
    }
}