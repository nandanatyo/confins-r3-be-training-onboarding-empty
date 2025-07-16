using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Response.Cust;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IIntegrationService
    {
        Task SendToRabbitMqFanoutForTrxLogging(string keyCode, string exchangeName, object value);
        Task GetCustDataFromAPI(ReqAddEditCustObj req);
        Task AddShippingThroughIntegration(ReqByOrderHIdObj req);
        Task SendToRabbitMqDirectForTrxLogging(string keyCode, string exchangeName, string routingKey, object value);
    }
}
