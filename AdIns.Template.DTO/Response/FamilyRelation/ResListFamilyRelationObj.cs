using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel.Base;
using AdIns.Template.DTO.Response.Reference;

namespace AdIns.Template.DTO.Response.FamilyRelation
{
    public class ResListFamilyRelationObj : BaseResponseObj
    {
        public List<ResFamilyRelationObj> ListFamilyRelation { get; set; }
    }
}
