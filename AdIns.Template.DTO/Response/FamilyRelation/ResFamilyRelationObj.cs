using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.Reference
{
    public class ResFamilyRelationObj : BaseResponseObj
    {
        public long RefFamilyRelationId { get; set; }
        public string FamilyRelationName { get; set; }
    }
}
