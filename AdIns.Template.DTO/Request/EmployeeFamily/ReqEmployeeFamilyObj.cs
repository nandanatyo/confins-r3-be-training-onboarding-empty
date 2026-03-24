using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.EmployeeFamily
{
    public class ReqEmployeeFamilyObj
    {
        public string FamilyName { get; set; }
        public long FamilyRelationId { get; set; }
        public string FamilyAddress { get; set; }
        public string PhoneNumber { get; set; }
    }
}
