using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Shipping;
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
    public class ShippingTrObService: BaseService, IShippingTrObService
    {
        private readonly TemplateContext context;

        public ShippingTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResShippingObj> GetShippingByOrderHNo(ReqByCodeObj request)
        {
            ResShippingObj res = await (from o in context.OrderH
                                        join s in context.Shipping
                                        on o.OrderHId equals s.OrderHId
                                        where o.OrderNo == request.code
                                        select new ResShippingObj
                                        {
                                            ReciverName = s.ReciverName,
                                            ShippingStat = s.ShippingStat,
                                            ShippingDt = s.ShippingDt
                                        }).FirstOrDefaultAsync();

            return res;
        }
    }
}
