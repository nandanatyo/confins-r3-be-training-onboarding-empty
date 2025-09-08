using AdIns.Prototype.DTO.CustomObj.Journal;
using AdIns.DataModel.Base;
using System.Collections.Generic;

namespace AdIns.Prototype.DTO.Response.Journal
{
    public class ResListJrMGroupDFactObj : BaseResponseObj
    {
        public List<JrMGroupDFactObj> jrMGroupDFacts { get; set; }
    }
}
