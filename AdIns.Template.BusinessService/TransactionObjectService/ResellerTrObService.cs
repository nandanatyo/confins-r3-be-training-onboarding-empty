using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class ResellerTrObService : BaseService, IResellerTrObService
    {
        private readonly TemplateContext context;

        public ResellerTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Reseller> GetResellerByCustId(ReqByIdObj req)
        {
            Reseller reseller = context.Reseller.Where(x => x.ResellerId == req.Id).FirstOrDefaultAsync().Result;
            return reseller;
        }
    }
}
