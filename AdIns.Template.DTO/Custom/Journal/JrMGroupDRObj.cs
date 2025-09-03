using System.Collections.Generic;

namespace AdIns.Prototype.DTO.CustomObj.Journal
{
    public class JrMGroupDRObj
    {
        public long JrMGroupDRId { get; set; }

        public long JrMHeaderRId { get; set; }

        public string GroupName { get; set; }

        public int DSeqNo { get; set; }

        public List<JrMGroupFactRObj> ListJrMGroupFactRObj { get; set; }

        public List<JrMItemValueRObj> ListJrMItemValueRObj { get; set; }
    }
}
