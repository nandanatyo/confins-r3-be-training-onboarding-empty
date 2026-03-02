using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.DataModel.Query;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.CustAddr;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.Order;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OrderTrService : BaseService, IOrderTrService
    {
        private readonly TemplateContext context;
        private readonly IProductTrObService iProductTrObService;
        private readonly IOrderTrObService iOrderTrObService;
        private readonly IRepository repository;
        public OrderTrService(TemplateContext context, 
            Func<BaseDbContext, IRepository> repository,
            IProductTrObService iProductTrObService,
            IOrderTrObService iOrderTrObService,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iOrderTrObService = iOrderTrObService;
        }
        [Decorate(typeof(TransactionHandler))]
        public async Task<OrderH> AddOrderHAndOrderD(ReqAddOrderHeaderAndOrderDetailObj request)
        {
 
            if (request.ListOrders == null || request.ListOrders.ListOrderDObj == null 
                || !request.ListOrders.ListOrderDObj.Any())
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                {
                    "ListOrders or ListOrderDObj is null"
                });
            }

            foreach(ReqOrderDObj orderDObj in request.ListOrders.ListOrderDObj)
            {
                ReqByIdObj reqById = new ReqByIdObj()
                {
                    Id = orderDObj.ProductId
                };
                var existingProduct = await iProductTrObService.GetProductById(reqById);
                if (existingProduct == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
                }
            }
            string orderNo = await GenerateOrderNo();
            OrderH newOrderH = new OrderH() { 
                CustId = request.CustId,
                OrderDt = request.OrderDt,
                OrderNo = orderNo,
                TotalAmount = request.TotalAmount,
            };

            decimal calculatedTotal = 0;

            List<ReqOrderDObj> listReq = request.ListOrders.ListOrderDObj;
            newOrderH.OrderDs = new List<OrderD>();
            foreach (ReqOrderDObj reqOrderDObj in listReq)
            {
                ReqByIdObj reqById = new ReqByIdObj()
                {
                    Id = reqOrderDObj.ProductId
                };
                var currentProduct = await iProductTrObService.GetProductById(reqById);
                decimal subTotal = currentProduct.Price * reqOrderDObj.Qty;
                OrderD newOrderD = new OrderD()
                {
                    ProductId = reqOrderDObj.ProductId,
                    Qty = reqOrderDObj.Qty,
                    SubTotal = subTotal,
                    Notes = reqOrderDObj.Notes,
                };
                newOrderH.OrderDs.Add(newOrderD);
                calculatedTotal += subTotal;
            }
            newOrderH.TotalAmount = calculatedTotal;
            try
            {
                await repository.AddAsync(newOrderH);
                await repository.SaveChangesAsync();

                return newOrderH;
            } catch(Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }
        public async Task<string> GenerateOrderNo()
        {
            string datePart = DateTime.Now.ToString("yyMMdd");
            string prefix = $"ORD";

            MasterSequence ms = await context.MasterSequence
                .Where(x => x.MasterSeqCode == prefix)
                .FirstOrDefaultAsync();

            //Ini kalo pake OrderH
            //int orderCount = await context.OrderH
            //    .Where(x => x.OrderNo.StartsWith(prefix))
            //    .CountAsync();

            //string orderNum = (orderCount + 1).ToString("D3");
            //return $"{prefix}{orderNum}";

            int nextSequenceNo;
            if (ms == null)
            {
                nextSequenceNo = 1;
                ms = new MasterSequence
                {
                    SequenceName = prefix,
                    SequenceNo = nextSequenceNo,
                    MasterSeqCode = prefix
                };
                await context.AddAsync(ms);
            }
            else
            {
                nextSequenceNo = ms.SequenceNo;
            }
            string orderNo = $"{prefix}{datePart}{nextSequenceNo:D3}";
            ms.SequenceNo = ms.SequenceNo++;
            await repository.SaveChangesAsync();
            return orderNo;
        }
    }
}
