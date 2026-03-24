using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Request.Employee
{
    public class ReqEmployeeFamilyObj: BaseRequestObj
    {
        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Family Name cannot be longer than 100 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Family Name cannot be empty")]
        public string FamilyName { get; set; }

        [Required(ErrorMessage = "RefFamilyRelationId cannot be empty")]
        public long RefFamilyRelationId { get; set; }
        public string FamilyRelation {  get; set; }

        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "Family Address cannot be longer than 200 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Family Address cannot be empty")]
        public string FamilyAddress { get; set; }

        [DataType(DataType.Text)]
        [StringLength(15, ErrorMessage = "Family Phone Number cannot be longer than 15 characters.")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Family Phone Number cannot be empty")]
        public string FamilyPhoneNumber { get; set; }
    }
}
