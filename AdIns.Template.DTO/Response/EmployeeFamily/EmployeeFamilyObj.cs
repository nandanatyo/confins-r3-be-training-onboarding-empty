using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.EmployeeFamily
{
    public class EmployeeFamilyObj
    {
        public string FamilyName { get; set; }
        public string FamilyRelation { get; set; }
        public long FamilyRelationId { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
    }
}
