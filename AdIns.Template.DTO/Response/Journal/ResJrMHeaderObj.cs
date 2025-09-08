using AdIns.Prototype.DTO.CustomObj.Journal;
using AdIns.DataModel.Base;
using System.Collections.Generic;

namespace AdIns.Prototype.DTO.Response.Journal
{
    public class ResJrMHeaderObj : BaseResponseObj
    {
        public long JrMHeaderId { get; set; }

        public string SubSystem { get; set; }

        public string TrxTypeCode { get; set; }

        public string TrxDesc { get; set; }

        public List<JrMEntityObj> JrMEntity { get; set; }

        public List<JrMHeaderFactObj> JrMHeaderFact { get; set; }

        public List<JrMGroupObj> JrMGroup { get; set; }
    }
}
