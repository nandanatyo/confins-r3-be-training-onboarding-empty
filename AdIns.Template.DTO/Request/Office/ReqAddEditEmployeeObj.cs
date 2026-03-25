using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.EmployeeFamily;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Office
{
    public class ReqAddEditOfficeObj : BaseRequestObj
    {
        public string OfficeCode { get; set; }
        public string OfficeName { get; set; }
        public bool MainBranch { get; set; }
        public long? OfficeParentId { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public long ZipcodeId { get; set; } 
        public List<AddEmployeeToOfficeObj> ListOfficeEmployeeObj { get; set; }
    }
}
