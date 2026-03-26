using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Family
{
    public class ReqEmployeeFamilyObj
    {
        public long EmployeeFamilyId { get; set; }
        public long EmployeeId { get; set; }
        public string FamilyName { get; set; }
        public long RefFamilyRelationId { get; set; }
        public string FamilyAddress { get; set; }
        public string FamilyPhoneNumber { get; set; }
    }
}
