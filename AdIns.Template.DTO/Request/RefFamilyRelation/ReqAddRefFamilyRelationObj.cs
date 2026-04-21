using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.RefFamilyRelation
{
    public class ReqAddRefFamilyRelationObj : BaseRequestObj
    {
        public bool IsActive { get; set; }

        [DataType(DataType.Text)]
        [StringLength(100, ErrorMessage = "Family Relation Name must not exceed {1}")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "Family Relation Name cannot be empty")]
        public string FamilyRelationName { get; set; }
    }
}
