using System;
using System.Collections.Generic;

namespace AdIns.Prototype.DTO.CustomObj.Journal
{
    public class ModelJournalObj
    {
        public string trxEventCode { get; set; }
        public string jrNo { get; set; }
        public string agrmntNo { get; set; }
        public string moduleCode { get; set; }
        public string trxCode { get; set; }
        public string trxNo { get; set; }
        public DateTime trxDate { get; set; }
        public string officeCode { get; set; }
        public string currCode { get; set; }
        public Dictionary<string, decimal> currencyRates { get; set; }
        public string reqUsername { get; set; }
        public Dictionary<string, byte[]> dataBytes { get; set; }
        public Dictionary<string, object> dataObjects { get; set; }
        public List<JrMHeaderRObj> listJrmHeader { get; set; }
    }
}
