using AdIns.Prototype.DTO.CustomObj.Journal;
using AdIns.DataModel.Base;
using System.Collections.Generic;

namespace AdIns.Prototype.DTO.Response.Journal
{
    public class ResListJrMHeaderFactObj : BaseResponseObj
    {
        public List<JrMHeaderFactObj> jrMHeaderFacts { get; set; }
    }
}
