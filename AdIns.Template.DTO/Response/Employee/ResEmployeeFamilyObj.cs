using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.Employee
{
    public class ResEmployeeFamilyObj : BaseResponseObj
    {
        public long EmployeeFamilyId { get; set; }
        public string FamilyName { get; set; }
        public string FamilyRelationName { get; set; } 
        public string FamilyAddress { get; set; }
        public string FamilyPhoneNumber { get; set; }
    }
}
