using System.Collections.Generic;
using AdIns.DataModel.Base;

namespace AdIns.Template.DTO.Response.FamilyRelation
{
    public class ResFamilyRelationListObj : BaseResponseObj
    {
        public List<ResFamilyRelationObj> FamilyRelations { get; set; }
    }
}