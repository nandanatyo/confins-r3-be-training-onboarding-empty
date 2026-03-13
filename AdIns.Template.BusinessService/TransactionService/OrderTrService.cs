using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.CustAddr;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Order;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.Product;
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
        private TemplateContext context;
        private IRepository repository;
        private readonly IOrderTrObService iOrderTrObService;
        private readonly ICustTrObService iCustTrObService;
        private readonly IProductTrObService iProductTrObService;

        public OrderTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IOrderTrObService iOrderTrObService, IProductTrObService iProductTrObService, ICustTrObService iCustTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iOrderTrObService = iOrderTrObService;
            this.iCustTrObService = iCustTrObService;
            this.iProductTrObService = iProductTrObService;
        }

        [Decorate(typeof(TransactionHandler))]

        public async Task<OrderH> AddOrderHAndOrderD(ReqAddOrderHObj request)
        {
            if (request == null || request.ListOrderDs == null || !request.ListOrderDs.Any())
            {
                throw new AdInsCustomException(ExceptionConstant.INVALID_DATA, new[] { "Request or ListOrderDs is null/empty" });
            }

            if (string.IsNullOrWhiteSpace(request.CustIdNo))
            {
                throw new AdInsCustomException(ExceptionConstant.INVALID_DATA, new[] { "CustIdNo is null" });
            }

            ReqByCodeObj reqIdNo = new ReqByCodeObj()
            {
                code = request.CustIdNo
            };

            Cust existingCust = await iCustTrObService.GetCustByIdNo(reqIdNo);
            if (existingCust == null)
            {
                throw new AdInsCustomException(ExceptionConstant.CUST_NOT_FOUND);
            }

            if (request.ShippingDt < request.OrderDt)
            {
                throw new AdInsCustomException(ExceptionConstant.INVALID_DATA, new[] { "ShippingDt cannot be earlier than OrderDt" });
            }

            OrderH newOrderH = new OrderH()
            {
                CustId = existingCust.CustId,
                OrderNo = GenerateOrderNo().Result,
                OrderDt = request.OrderDt == DateTime.MinValue ? DateTime.Now : request.OrderDt,
            };

            decimal totalAmount = 0;

            List<ReqOrderDObj> ListReq = request.ListOrderDs;
            var productCodes = ListReq.Select(x => x.ProductCode).ToList();

            var products = await context.Product
                .Where(p => productCodes.Contains(p.ProductCode))
                .ToListAsync();

            foreach (ReqOrderDObj req in ListReq)
            {
                if (string.IsNullOrWhiteSpace(req.ProductCode))
                {
                    throw new AdInsCustomException(ExceptionConstant.INVALID_DATA, new[] { "ProductCode is null" });
                }

                if (req.Qty <= 0)
                {
                    throw new AdInsCustomException(ExceptionConstant.INVALID_DATA, new[] { "Qty must be greater than 0" });
                }

                var existingProduct = products
                    .FirstOrDefault(p => p.ProductCode == req.ProductCode);

                if (existingProduct == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Product Code not found" });
                }

                decimal subtotal = existingProduct.Price * req.Qty;

                OrderD newOrderD = new OrderD()
                {
                    ProductId = existingProduct.ProductId,
                    Qty = req.Qty,
                    Subtotal = subtotal,
                    Notes = req.Notes,
                };

                totalAmount += subtotal;

                newOrderH.OrderDs.Add(newOrderD);
            }

            Shipping newShipping = new Shipping()
            {
                ShippingDt = request.ShippingDt == DateTime.MinValue ? DateTime.Now : request.ShippingDt,
                ReciverName = request.ReciverName,
                ShippingStat = request.ShippingStat,
            };

            newOrderH.Shippings = newShipping;
            newOrderH.TotalAmount = totalAmount;

            try
            {
                await repository.AddAsync(newOrderH);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

            return newOrderH;
        }

        public async Task<OrderH> UpdOrderHAndOrderD(ReqAddOrderHObj request)
        {
            if (request == null || request.ListOrderDs == null || !request.ListOrderDs.Any())
            {
                throw new AdInsCustomException(ExceptionConstant.INVALID_DATA, new[] { "Request or ListOrderDs is null/empty" });
            }

            if (string.IsNullOrWhiteSpace(request.CustIdNo))
            {
                throw new AdInsCustomException(ExceptionConstant.INVALID_DATA, new[] { "CustIdNo is null" });
            }

            Cust existingCust = await iCustTrObService.GetCustByIdNo(new ReqByCodeObj { code = request.CustIdNo });
            if (existingCust == null)
            {
                throw new AdInsCustomException(ExceptionConstant.CUST_NOT_FOUND);
            }

            if (request.ShippingDt < request.OrderDt)
            {
                throw new AdInsCustomException(ExceptionConstant.INVALID_DATA, new[] { "ShippingDt cannot be earlier than OrderDt" });
            }

            OrderH existingOrderH = await iOrderTrObService.GetOrderHByCode(new ReqByCodeObj { code = request.OrderNo });
            if (existingOrderH == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Order not found" });
            }

            existingOrderH.CustId = existingCust.CustId;
            existingOrderH.OrderDt = request.OrderDt == DateTime.MinValue ? DateTime.Now : request.OrderDt;
            var oldOrderD = context.OrderD.Where(x => x.OrderHId == existingOrderH.OrderHId).ToList();

            context.OrderD.RemoveRange(oldOrderD);

            decimal totalAmount = 0;

            List<ReqOrderDObj> ListReq = request.ListOrderDs;
            var productCodes = ListReq.Select(x => x.ProductCode).ToList();

            var products = await context.Product
                .Where(p => productCodes.Contains(p.ProductCode))
                .ToListAsync();


            foreach (ReqOrderDObj req in ListReq)
            {
                if (string.IsNullOrWhiteSpace(req.ProductCode))
                {
                    throw new AdInsCustomException(ExceptionConstant.INVALID_DATA, new[] { "ProductCode is null" });
                }

                if (req.Qty <= 0)
                {
                    throw new AdInsCustomException(ExceptionConstant.INVALID_DATA, new[] { "Qty must be greater than 0" });
                }

                var existingProduct = products
                    .FirstOrDefault(p => p.ProductCode == req.ProductCode);

                if (existingProduct == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Product Code not found" });
                }

                decimal subtotal = existingProduct.Price * req.Qty;

                OrderD newOrderD = new OrderD()
                {
                    OrderHId = existingOrderH.OrderHId,
                    ProductId = existingProduct.ProductId,
                    Qty = req.Qty,
                    Subtotal = subtotal,
                    Notes = req.Notes,
                };

                totalAmount += subtotal;

                existingOrderH.OrderDs.Add(newOrderD);
            }

            Shipping existingShipping = await context.Shipping.Where(x => x.OrderHId == existingOrderH.OrderHId).FirstOrDefaultAsync();
            existingShipping.ShippingDt = request.ShippingDt == DateTime.MinValue ? DateTime.Now : request.ShippingDt;
            existingShipping.ReciverName = request.ReciverName;
            existingShipping.ShippingStat = request.ShippingStat;
            existingOrderH.TotalAmount = totalAmount;

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

            return existingOrderH;
        }

        public async Task<string> GenerateOrderNo()
        {
            string TodayDate = DateTime.Now.ToString("yyMMdd");
            string orderPrefix = "ORD";

            MasterSequence ms = await context.MasterSequence.Where(x => x.MasterSeqCode == orderPrefix).FirstOrDefaultAsync();

            int nextSequenceNo;
            if (ms == null)
            {
                nextSequenceNo = 1;
                ms = new MasterSequence
                {
                    SequenceName = orderPrefix,
                    SequenceNo = nextSequenceNo,
                    MasterSeqCode = orderPrefix
                };
                await context.AddAsync(ms);
            }
            else
            {
                nextSequenceNo = ms.SequenceNo;
            }

            string orderNo = $"{orderPrefix}{TodayDate}{nextSequenceNo:D3}";
            ms.SequenceNo = nextSequenceNo + 1;
            await repository.SaveChangesAsync();
            return orderNo;
        }
    }
}
