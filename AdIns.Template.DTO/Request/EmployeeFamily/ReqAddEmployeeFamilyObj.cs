using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.EmployeeFamily
{
    public class ReqAddEmployeeFamilyObj : BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Family Name length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Family Name cannot be empty!")]
        public string FamilyName { get; set; }

        [Required]
        public long RefFamilyRelationId { get; set; }

        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Family Address length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Family Address cannot be empty!")]
        public string FamilyAddress { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Family Phone Number length must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Family Phone Number cannot be empty!")]
        public string FamilyPhoneNumber { get; set; }
    }
}
