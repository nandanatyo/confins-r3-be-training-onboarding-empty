using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Request.product;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OrderDTrService: BaseService, IOrderDTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IOrderDTrObService iOrderDTrObService;
        private readonly IProductTrObService iProductTrObService;

        public OrderDTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IOrderDTrObService iOrderDTrObService,
            IProductTrObService iProductTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iOrderDTrObService = iOrderDTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<OrderD> AddOrderD(ReqOrderDObj req)
        {
            ReqByIdObj reqById = new ReqByIdObj()
            {
                id = req.OrderDId
            };

            OrderD currentOrderD = iOrderDTrObService.GetOrderDById(reqById).Result;
            if (currentOrderD != null) 
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_ID);
            }

            reqById.id = req.ProductId;

            Product currentProduct = iProductTrObService.GetProductById(reqById).Result;
            if (currentProduct == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    new[] { "Product ID:" + reqById.id + " not found" });
            }

            OrderD newOrderD = new OrderD()
            {
                OrderHId = req.OrderHId,
                ProductId = req.ProductId,
                Qty = req.Qty,
                Subtotal = req.Qty * currentProduct.Price
            };

            try
            {
                await repository.AddAsync(newOrderD);
                await repository.SaveChangesAsync();
                return newOrderD;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

        }
    }
}
