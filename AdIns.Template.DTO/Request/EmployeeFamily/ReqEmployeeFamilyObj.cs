using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.EmployeeFamily
{
    public class ReqEmployeeFamilyObj
    {

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Family name must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Family Name cannot be empty")]
        public string FamilyName { get; set; }

        [Required(ErrorMessage = "Family Relation ID must not be empty")]
        public long RefFamilyRelationId { get; set; }

        [Required(ErrorMessage = "Employee ID must not be empty")]
        public long EmployeeId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Family address must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Family address cannot be empty")]
        public string FamilyAddress { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Family phone number must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Family phone number cannot be empty")]
        public string FamilyPhoneNumber { get; set; }
    }
}
