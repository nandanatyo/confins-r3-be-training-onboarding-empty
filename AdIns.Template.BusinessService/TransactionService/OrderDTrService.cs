using AdIns.Core.Service;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OrderDTrService : BaseService, IOrderDTrService
    {
        private readonly IProductTrObService productService;
        private readonly TemplateContext context;

        public OrderDTrService(
            TemplateContext context,
            IHttpContextAccessor accessor,
            IProductTrObService productService
        ) : base(accessor)
        {
            this.context = context;
            this.productService = productService;
        }

        public async Task<OrderD> CreateOrderDetail(long productId, int qty, string notes)
        {
            if (qty <= 0)
                throw new AdInsCustomException("Qty must be greater than 0");

            Product product = await productService.GetProductByProductId(productId);

            if (product == null)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Product" });

            if (product.Stock < qty)
                throw new AdInsCustomException("Stock not enough");

            decimal subtotal = product.Price * qty;

            // Kurangi stock
            product.Stock -= qty;
            context.Product.Update(product);

            return new OrderD
            {
                ProductId = productId,
                Qty = qty,
                Subtotal = subtotal,
                Notes = notes
            };
        }
    }
}
