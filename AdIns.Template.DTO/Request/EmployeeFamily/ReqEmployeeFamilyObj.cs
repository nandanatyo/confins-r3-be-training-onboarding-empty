using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.EmployeeFamily
{
    public class ReqEmployeeFamilyObj : BaseRequestObj
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Employee ID cannot be empty")]
        public long EmployeeId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Ref Family Relation ID cannot be empty")]
        public long RefFamilyRelationId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Family Name cannot be empty")]
        public string FamilyName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Family Address cannot be empty")]
        public string FamilyAddress { get; set; }
        
        [Required(AllowEmptyStrings = false, ErrorMessage = "Family Phone Number cannot be empty")]
        public string FamilyPhoneNumber { get; set; }
    }
}
