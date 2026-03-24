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
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Family name cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Family name cannot be empty")]
        public string FamilyName { get; set; }



        [Required(AllowEmptyStrings = false, ErrorMessage = "Family relation cannot be empty")]
        public long RefFamilyRelationId { get; set; }



        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Family address cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Family address cannot be empty")]
        public string FamilyAddress { get; set; }



        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Family phone number cannot be more than {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Family phone number cannot be empty")]
        public string FamilyPhoneNumber { get; set; }


        [Required]
        public long EmployeeId { get; set; }
    }
}
