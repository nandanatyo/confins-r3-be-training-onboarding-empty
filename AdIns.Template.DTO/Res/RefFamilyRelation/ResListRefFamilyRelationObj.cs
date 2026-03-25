using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Res.FamilyRelation
{
    public class ResListRefFamilyRelationObj : BaseResponseObj
    {
        public List<ResRefFamilyRelationObj> ListFamilyRelationsObj { get; set; }
    }
}
