using AdIns.Prototype.DTO.CustomObj.Journal;
using AdIns.DataModel.Base;
using System.Collections.Generic;

namespace AdIns.Prototype.DTO.Response.Journal
{
    public class ResListJrMGroupObj : BaseResponseObj
    {
        public List<JrMGroupObj> jrMGroups { get; set; }
    }
}
