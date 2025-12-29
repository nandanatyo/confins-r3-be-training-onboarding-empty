using System;
using System.Collections.Generic;

namespace AdIns.Prototype.DTO.CustomObj.Journal
{
    public class JrMHeaderRObj
    {
        public long JrMHeaderRId { get; set; }

        public string TrxSubSystem { get; set; }

        public string TrxEventCode { get; set; }

        public string TrxTypeCode { get; set; }

        public string TrxNo { get; set; }

        public DateTime TrxDt { get; set; }

        public string TrxOfficeCode { get; set; }

        public string TrxUsername { get; set; }

        public string JrNo { get; set; }

        public DateTime JrReqDt { get; set; }

        public string ErrMsg { get; set; }

        public string HasBeenRerun { get; set; }

        public List<JrMHeaderFactRObj> ListJrMHeaderFactRObj { get; set; }

        public List<JrMGroupDRObj> ListJrMGroupDRObj { get; set; }
    }
}
