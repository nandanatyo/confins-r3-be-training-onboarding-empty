using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.RefFamilyRelation
{
    public class ResAllRefFamilyRelationObj : BaseResponseObj
    {
        public List<ResRefFamilyRelationObj> RefFamilyRelationObjList { get; set; }
    }
}
