using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Shipping;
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
    public class ShippingTrObService : BaseService, IShippingTrObService
    {
        private readonly TemplateContext context;

        public ShippingTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Shipping> GetUpdateShippingByShippingId(ReqByIdObj req)
        {
            Shipping shipping = context.Shipping.Where(x => x.ShippingId == req.Id).FirstOrDefaultAsync().Result;

            return shipping;
        }
        public async Task<Shipping> GetShippingByShippingDt(ReqByShippingDtObj req)
        {
            Shipping shipping = context.Shipping.Where(x => x.ShippingDt == req.ShippingDt).FirstOrDefaultAsync().Result;

            return shipping;
        }
        public async Task<ResListShippingObj> GetListTop10Shippings()
        {
            ResListShippingObj res = new ResListShippingObj();
            res.ListShoppingObj = (from s in context.Shipping
                                   .OrderByDescending(s => s.ShippingDt)
                                   .Take(10)
                                   select new ResShippingObj
                                   {
                                       ShippingId = s.ShippingId,
                                       OrderHId = s.OrderHId,
                                       ShippingDt = s.ShippingDt,
                                       ReceiverName = s.ReceiverName,
                                       ShippingStat = s.ShippingStat
                                   }).ToList();

            return res;
        }


    }
}
