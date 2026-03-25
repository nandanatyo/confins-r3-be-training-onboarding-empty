using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.request.employee
{
    public class ReqEmployeeFamilyObj
    {
        [Required]
        public long RefFamilyRelationId { get; set; }

        [Required, StringLength(100)]
        public string FamilyName { get; set; }

        [Required, StringLength(200)]
        public string FamilyAddress { get; set; }

        [Required, StringLength(15)]
        public string FamilyPhoneNumber { get; set; }
    }
}