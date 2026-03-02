using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DTO.Request.OrderH;
using AdIns.Service.QueryService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Response.Order;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OrderTrService : BaseService, IOrderTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IProductTrObService iProductTrObService;
        private readonly IOrderTrObService iOrderTrObService;

        public OrderTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository, 
            IProductTrObService iProductTrObService, IOrderTrObService iOrderTrObService, 
            IHttpContextAccessor ContextAncessor) 
            : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iOrderTrObService = iOrderTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<OrderH> AddOrderHAndOrderD(ReqAddOrderHObj req)
        {
            decimal totalAmount = 0;
            foreach(ReqOrderDObj orderD in req.ListOrderDs.ListOrderD)
            {
                ReqByIdObj reqId = new()
                {
                    Id = orderD.ProductId
                };
                Product existingProduct = await iProductTrObService.GetProductById(reqId);
                if (existingProduct == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                    {
                        "Product not found"
                    });
                }
                totalAmount += orderD.Qty * existingProduct.Price;
            }
            if (req.ListOrderDs == null || req.ListOrderDs.ListOrderD == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                {
                    "ListOrderDs or ListOrderD is null"
                });
            }
            ResGenerateOrderNoObj orderNoObj = await iOrderTrObService.GenerateOrderNo();
            OrderH orderH = new()
            {
                CustId = req.CustId,
                OrderNo = orderNoObj.OrderNo,
                TotalAmount = totalAmount,
                OrderDt = req.OrderDt
            };
            foreach(ReqOrderDObj d in req.ListOrderDs.ListOrderD)
            {
                OrderD orderD = new()
                {
                    ProductId = d.ProductId,
                    Qty = d.Qty,
                    Subtotal = d.Subtotal,
                    Notes = d.Notes
                };
                orderH.OrderDs.Add(orderD);
            }
            try
            {
                await repository.AddAsync(orderH);
                await repository.SaveChangesAsync();
                return orderH;
            }catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }
    }
}
