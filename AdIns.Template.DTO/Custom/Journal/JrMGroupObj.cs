using System.Collections.Generic;

namespace AdIns.Prototype.DTO.CustomObj.Journal
{
    public class JrMGroupObj
    {
        public long JrMGroupId { get; set; }

        public long JrMHeaderId { get; set; }

        public string GroupName { get; set; }

        public List<JrMGroupDFactObj> JrMGroupDFact { get; set; }

        public List<JrMItemValueObj> JrMItemValue { get; set; }
    }
}
