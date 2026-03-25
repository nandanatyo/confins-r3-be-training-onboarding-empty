using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace AdIns.Template.DTO.Request.EmployeeFamily
{
    public class ReqEmployeeFamilyObj
    {
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Family Name cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Family Name cannot be empty")]
        public string FamilyName { get; set; }

        [Required(ErrorMessage = "Family Relatioo Id cannot be empty")]
        [Range(1, long.MaxValue, ErrorMessage = "Family Relation Id must be greater than 0")]
        public long FamilyRelationId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Family Address cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Family Address cannot be empty")]
        public string FamilyAddress { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Family Phone Number cannot be more than {1} characters")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Family Phone Number cannot be empty")]
        public string PhoneNumber { get; set; }
    }
}
