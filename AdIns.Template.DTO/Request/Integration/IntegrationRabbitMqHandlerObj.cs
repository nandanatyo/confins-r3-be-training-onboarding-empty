using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.RabbitMQ
{
    public class IntegrationRabbitMqHandlerObj
    {
        public string Payload { get; set; }
        public string IntegrationMapCode { get; set; }
        [AllowNull]
        public string QueueName { get; set; }
        public string TrxNo { get; set; }
        public string SystemFrom { get; set; }
    }
}
