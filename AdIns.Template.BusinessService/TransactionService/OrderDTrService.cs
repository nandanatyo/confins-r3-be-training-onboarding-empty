using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Order;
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
    public class OrderDTrService : BaseService, IOrderDTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly ITemplateGenericTrService iTemplateGenericTrService;

        public OrderDTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository,
            IHttpContextAccessor iHttpContextAccessor, ITemplateGenericTrService iTemplateGenericTrService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iTemplateGenericTrService = iTemplateGenericTrService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<OrderH> AddOrderHAndOrderD(ReqAddOrderHAndOrderDObj req)
        {
            try
            {
                if (req == null || req.ListOrderDObj == null || req.ListOrderDObj.Count == 0)
                {
                    throw new AdInsCustomException(ExceptionConstant.ORDER_LIST_DETAIL_EMPTY, new[]
                    {string.IsNullOrEmpty(req.IdNo) ? req.IdNo : ""});
                }
                if (string.IsNullOrEmpty(req.IdNo))
                {
                    throw new AdInsCustomException(ExceptionConstant.IDNO_IS_EMPTY);
                }

                var cust = await context.Cust.Where(x => x.IdNo == req.IdNo).FirstOrDefaultAsync();
                if (cust == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.CUST_NOT_FOUND, new[]
                    {req.IdNo});
                }

                var transactionCode = CommonConstant.ORDER_NO_PREFIX;

                // generate OrderH
                var newOrderH = new OrderH()
                {
                    OrderNo = await iTemplateGenericTrService.GenerateOrderNo(transactionCode),
                    OrderDt = DateTime.Now,
                    CustId = cust.CustId,
                    OrderStat = req.OrderStat,
                };

                // mengisi OrderD
                decimal totalAmount = 0;
                var orderDList = new List<OrderD>();

                foreach(var obj in req.ListOrderDObj)
                {
                    // validasi masing-masing order detail
                    if (obj.Qty <= 0 || obj.Price <= 0)
                    {
                        throw new AdInsCustomException(ExceptionConstant.QTY_PRICE_INVALID, new[]
                        {obj.productCode});
                    }
                    if (string.IsNullOrEmpty(obj.productCode))
                    {
                        throw new AdInsCustomException(ExceptionConstant.PRODUCT_CODE_NOT_FOUND, new[]
                        {obj.productCode});
                    } 

                    var product = await context.Product.Where(x => x.ProductCode == obj.productCode).FirstOrDefaultAsync();

                    if (product == null)
                    {
                        throw new AdInsCustomException(ExceptionConstant.PRODUCT_CODE_NOT_FOUND, new[]
                        {obj.productCode});
                    }

                    decimal subTotal = product.Price * obj.Qty;
                    totalAmount += subTotal;

                    // populate OrderD
                    var orderD = new OrderD()
                    {
                        ProductId = product.ProductId,
                        Qty = obj.Qty,
                        Subtotal = subTotal,
                        Notes = obj.Notes,
                    };

                    orderDList.Add(orderD);
                }
                newOrderH.TotalAmount = totalAmount;
                newOrderH.OrderDs = orderDList;
                await repository.AddAsync(newOrderH);
                await repository.SaveChangesAsync();
                return newOrderH;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteOrderHAndOrderD(ReqByCodeObj req)
        {
            try
            {
                ReqByCodeObj reqByCode = new ReqByCodeObj() { Code = req.Code };

                OrderH orderH = await context.OrderH.Where(x => x.OrderNo == reqByCode.Code).FirstOrDefaultAsync();
                if (orderH == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.ORDER_NO_NOT_FOUND, new[]
                    {reqByCode.Code});
                }

                List<OrderD> listOrderD = await context.OrderD.Where(x => x.OrderHId == orderH.OrderHId).ToListAsync();

                // Remove context
                context.OrderD.RemoveRange(listOrderD);
                context.OrderH.Remove(orderH);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
