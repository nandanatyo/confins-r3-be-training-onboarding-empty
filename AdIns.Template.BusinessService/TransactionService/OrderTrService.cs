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
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Order;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Request.OrderH;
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
        private readonly ICustTrObService iCustTrObService;
        public OrderTrService(TemplateContext context,
            Func<BaseDbContext, IRepository> repository,
            IProductTrObService iProductTrObService,
            IOrderTrObService iOrderTrObService,
            IHttpContextAccessor iHttpContextAccessor,
            ICustTrObService iCustTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iOrderTrObService = iOrderTrObService;
            this.iCustTrObService = iCustTrObService;
        }
        [Decorate(typeof(TransactionHandler))]
        public async Task<OrderH> AddOrderHAndOrderD(ReqAddOrderHeaderAndOrderDetailObj request)
        {

            if (request.ListOrderDObj == null
                || !request.ListOrderDObj.Any())
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                {
                    "ListOrders or ListOrderDObj is null"
                });
            }

            foreach (ReqOrderDObj orderDObj in request.ListOrderDObj)
            {
                ReqByCodeObj reqByCode = new ReqByCodeObj()
                {
                    Code = orderDObj.ProductCode
                };
                var existingProduct = await iProductTrObService.GetProductByCode(reqByCode);
                if (existingProduct == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
                }
            }

            string orderNo = await GenerateOrderNo();

            ReqByCodeObj IdNo = new ReqByCodeObj()
            {
                Code = request.IdNo
            };

            Cust cust = await iCustTrObService.GetCustAndCustAddrDataByIdNo(IdNo);

            OrderH newOrderH = new OrderH()
            {
                CustId = cust.CustId,
                OrderDt = request.OrderDt,
                OrderNo = orderNo,
                TotalAmount = request.TotalAmount,
            };

            decimal calculatedTotal = 0;

            List<ReqOrderDObj> listReq = request.ListOrderDObj;
            newOrderH.OrderDs = new List<OrderD>();
            foreach (ReqOrderDObj reqOrderDObj in listReq)
            {
                ReqByCodeObj reqByCode = new ReqByCodeObj()
                {
                    Code = reqOrderDObj.ProductCode
                };

                var currentProduct = await iProductTrObService.GetProductByCode(reqByCode);

                decimal subTotal = currentProduct.Price * reqOrderDObj.Qty;
                OrderD newOrderD = new OrderD()
                {
                    ProductId = currentProduct.ProductId,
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
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<OrderH> EditOrderHAndOrderD(ReqEditOrderHeaderAndOrderDetailObj request)
        {

            if (request.ListOrderDObj == null
                || !request.ListOrderDObj.Any())
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                {
                    "ListOrders or ListOrderDObj is null"
                });
            }

            ReqByIdObj custId = new ReqByIdObj()
            {
                Id = request.CustId
            };

            foreach (ReqOrderDObj orderDObj in request.ListOrderDObj)
            {
                ReqByCodeObj reqByCode = new ReqByCodeObj()
                {
                    Code = orderDObj.ProductCode
                };
                var existingProduct = await iProductTrObService.GetProductByCode(reqByCode);
                if (existingProduct == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
                }
            }


            ReqByCodeObj IdNo = new ReqByCodeObj()
            {
                Code = request.IdNo
            };

            Cust cust = await iCustTrObService.GetCustAndCustAddrDataByIdNo(IdNo);

            ReqByCodeObj OrderNo = new ReqByCodeObj()
            {
                Code = request.OrderNo
            };

            OrderH existingOrder = await iOrderTrObService.GetOrderWithDetailsByOrderNo(OrderNo);

            if (existingOrder == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            existingOrder.CustId = request.CustId;
            existingOrder.OrderNo = request.OrderNo;
            existingOrder.OrderDt = request.OrderDt;

            List <OrderD> ListOrderD = await context.OrderD.Where(x => x.OrderHId == existingOrder.OrderHId).ToListAsync();

            //context.OrderD.RemoveRange(ListOrderD);

            //repository.RemoveRange(existingOrder.OrderDs.ToList<object>());

            decimal calculatedTotal = 0;

            List<ReqOrderDObj> listReq = request.ListOrderDObj;

            foreach (ReqOrderDObj reqOrderDObj in request.ListOrderDObj)
            {
                ReqByCodeObj reqByCode = new ReqByCodeObj()
                {
                    Code = reqOrderDObj.ProductCode
                };

                var currentProduct = await iProductTrObService.GetProductByCode(reqByCode);

                if (currentProduct == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
                }

                decimal subTotal = currentProduct.Price * reqOrderDObj.Qty;

                OrderD newOrderD = new OrderD()
                {
                    ProductId = currentProduct.ProductId,
                    Qty = reqOrderDObj.Qty,
                    SubTotal = subTotal,
                    Notes = reqOrderDObj.Notes
                };

                existingOrder.OrderDs.Add(newOrderD);
                calculatedTotal += subTotal;
            }

            existingOrder.TotalAmount = calculatedTotal;
            try
            {
                await repository.SaveChangesAsync();
                return existingOrder;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }
        public async Task<string> GenerateOrderNo()
        {
            string todayDate = DateTime.Now.ToString("yyMMdd");
            string orderPrefix = "ORD";

            MasterSequence ms = await context.MasterSequence
                .Where(x => x.MasterSeqCode == orderPrefix)
                .FirstOrDefaultAsync();

            if (ms == null)
            {
                ms = new MasterSequence
                {
                    MasterSeqCode = orderPrefix,
                    SequenceName = orderPrefix,
                    SequenceNo = 1
                };

                await context.MasterSequence.AddAsync(ms);
            }

            int nextSequenceNo = ms.SequenceNo;

            string orderNo = $"{orderPrefix}{todayDate}{nextSequenceNo:D4}";

            ms.SequenceNo++;

            await context.SaveChangesAsync();

            return orderNo;
        }
    }
}
