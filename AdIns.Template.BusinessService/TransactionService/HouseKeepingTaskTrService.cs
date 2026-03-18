using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class HouseKeepingTaskTrService : BaseService, IHouseKeepingTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private IIntegrationService iIntegrationService;
        private IConfiguration iConfiguration;

        public HouseKeepingTaskTrService(TemplateContext context,
        IHttpContextAccessor iHttpContextAccessor,
        Func<BaseDbContext, IRepository> repository,
        IIntegrationService integrationService,
        IConfiguration iConfiguration) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iIntegrationService = integrationService;
            this.iConfiguration = iConfiguration;
        }

        public async Task DeleteHouseKeepingTask(ReqDeleteHouseKeepingTaskObj req)
        {
            await iIntegrationService.SendToRabbitMqDirectForTrxLogging(
                iConfiguration[CommonConstant.SEND_HOTEL_DATA_ROUTE_KEY], "ex.sendhoteldata", "queue.deletehousekeeping_hardian",
                new IntegrationRabbitMqHandlerObj()
                {
                    Payload = JsonConvert.SerializeObject(req, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }),
                    IntegrationMapCode = "HOUSEKEEPINGTASK_HARDIAN",
                    SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                    TrxNo = "TEst Send Hotel Data Test"
                });
        }
    }
}
