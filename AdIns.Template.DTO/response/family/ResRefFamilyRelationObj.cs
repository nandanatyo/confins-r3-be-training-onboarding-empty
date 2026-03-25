using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.response.family
{
    public class ResRefFamilyRelationObj : BaseResponseObj
    {
        public long RefFamilyRelationId { get; set; }
        public string FamilyRelationName { get; set; }
    }
}