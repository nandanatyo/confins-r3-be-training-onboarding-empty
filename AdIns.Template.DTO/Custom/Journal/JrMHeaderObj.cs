using System.Collections.Generic;

namespace AdIns.Prototype.DTO.CustomObj.Journal
{
    public class JrMHeaderObj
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
