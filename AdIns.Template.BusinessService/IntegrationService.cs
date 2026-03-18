using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.DataModel.Generic;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.DTO.Report;
using AdIns.Foundation.DTO.Response.Cust;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.Interface;
using AdIns.Util.Extensions;
using AdIns.Util.HttpClientManager;
using AdIns.Util.Setting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService
{

    public class IntegrationService : BaseService, IIntegrationService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IConfiguration iConfiguration;
        private readonly IRabbitManagerService iRabbitManagerService;
        public IntegrationService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IRabbitManagerService iRabbitManagerService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRabbitManagerService = iRabbitManagerService;
        }

        public virtual async Task SendToRabbitMqFanoutForTrxLogging(string keyCode, string exchangeName, object value)
        {
            KeyValueObj keyValueObj = new KeyValueObj
            {
                Key = keyCode,
                Value = value
            };
            iRabbitManagerService.Publish(keyValueObj, exchangeName, "fanout", "");
        }

        public virtual async Task SendToRabbitMqDirectForTrxLogging(string keyCode, string exchangeName, string routingKey, object value)
        {
            KeyValueObj keyValueObj = new KeyValueObj
            {
                Key = keyCode,
                Value = value
            };
            iRabbitManagerService.Publish(keyValueObj, exchangeName, "direct", routingKey);
        }

        //public virtual async Task GetCustDataFromAPI(ReqAddEditCustObj req)
        //{
        //    string url = AppConfiguration.AppSetting[CommonConstant.CONNECTION_STRING_INTEGRATION];
        //    string apipath = "v1/Api/Integration/APIHandler";
        //    string token = AppConfiguration.AppSetting[CommonConstant.CONNECTION_STRING_TOKEN];
        //    Console.WriteLine($"Token: {token}");
        //    IntegrationRabbitMqHandlerObj integrationObj = new IntegrationRabbitMqHandlerObj()
        //    {
        //        Payload = JsonConvert.SerializeObject(req, Formatting.None,
        //            new JsonSerializerSettings()
        //            {
        //                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
        //            }),
        //        IntegrationMapCode = CommonConstant.INTEGRATION_MAPPING_CODE_SEND_CUST_DATA,
        //        SystemFrom = "AIT_TRAINING",
        //        TrxNo = Guid.NewGuid().ToString()
        //    };

        //    ResCustObj response = await HttpHelper.PostRequest<ResCustObj>(url, apipath, token, integrationObj);
        //}

        //public virtual async Task AddShippingThroughIntegration(ReqByOrderDataObj req)
        //{
        //    string url = AppConfiguration.AppSetting[CommonConstant.CONNECTION_STRING_INTEGRATION];
        //    string apipath = CommonConstant.API_PATH_API_HANDLER;
        //    string token = AppConfiguration.AppSetting[CommonConstant.CONNECTION_STRING_TOKEN];

        //    IntegrationRabbitMqHandlerObj integrationObj = new IntegrationRabbitMqHandlerObj()
        //    {
        //        Payload = JsonConvert.SerializeObject(req, Formatting.None,
        //            new JsonSerializerSettings()
        //            {
        //                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
        //            }),
        //        IntegrationMapCode = CommonConstant.INTEGRATION_MAPPING_CODE_ADD_SHIPPING,
        //        SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
        //        TrxNo = Guid.NewGuid().ToString()
        //    };

        //    ResCustObj response = await HttpHelper.PostRequest<ResCustObj>(url, apipath, token, integrationObj);
        //}
    }
}
