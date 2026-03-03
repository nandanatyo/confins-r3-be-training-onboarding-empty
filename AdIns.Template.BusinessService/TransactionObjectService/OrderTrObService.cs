using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class OrderTrObService : BaseService, IOrderTrObService
    {
        private readonly TemplateContext context;

        public OrderTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<decimal> CalculateSubtotal(long productId, int quantity)
        {
            var product = await Task.Run(() => context.Products.FirstOrDefault(p => p.ProductId == productId));
            if (product == null)
            {
                throw new Exception("Product not found");
            }
            decimal total = product.Price * quantity;
            return total;
        }

        public Task<string> GenerateOrderNumber()
        {
            return Task.FromResult($"{DateTime.Now:yyyyMMddHH}");
        }

        public Task<OrderH> GetOrderHById(long id)
        {
            OrderH orderH = context.OrderHs.FirstOrDefault(o => o.OrderHId == id);
            return Task.FromResult(orderH);
        }


    }
}
