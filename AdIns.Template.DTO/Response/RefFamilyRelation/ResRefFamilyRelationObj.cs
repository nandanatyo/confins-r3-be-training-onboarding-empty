using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RefFamilyRelation
{
    public class ResRefFamilyRelationObj : BaseResponseObj
    {
        public long RefFamilyRelationId { get; set; }
        public bool IsActive { get; set; }
        public string FamilyRelationName { get; set; }
    }
}
