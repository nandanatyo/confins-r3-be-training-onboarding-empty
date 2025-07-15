using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Integration
{
    public class IntegrationAPIHandlerObj
    {
        public string Payload { get; set; }
        public string IntegrationMapCode { get; set; }
        public string TrxNo { get; set; }
        public string SystemFrom { get; set; }
    }
}
