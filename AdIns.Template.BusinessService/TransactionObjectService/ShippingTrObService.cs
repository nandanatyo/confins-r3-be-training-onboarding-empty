using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.RefAddr;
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

        public async Task<ResShippingListObj> GetAllWishlist()
        {
            ResShippingListObj res = new ResShippingListObj();

            res.ListShippingObj = (from c in context.Shipping
                                   select new ResShippingObj
                                   {
                                       OrderHId = c.OrderHId,
                                       ReceiverName = c.ReceiverName,
                                       ShippingDate = c.ShippingDate,
                                       ShippingState = c.ShippingState,
                                   }).ToList();
            return res;
        }
    }
}
