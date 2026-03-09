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
using Org.BouncyCastle.Ocsp;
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
        private readonly IGenericTrService iGenericTrService;
        public OrderDTrService(TemplateContext context,Func<BaseDbContext,IRepository>repository, IGenericTrService iGenericTrService, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
           this.iGenericTrService = iGenericTrService;

        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<OrderH> AddOrderHAndOrderD(ReqAddOrderHAndOrderDObj req)
        {
            try
            {
                // melakukan validasi untuk list orderD
                if(req == null || req.ListOrderDObj == null || req.ListOrderDObj.Count == 0 )
                {
                    throw new AdInsCustomException(ExceptionConstant.ORDER_LIST_DETAIL_EMPTY, new[] { req.IdNo });
                }

                if (string.IsNullOrEmpty(req.IdNo))
                {
                    throw new AdInsCustomException(ExceptionConstant.ID_NO_IS_EMPTY, new[] { req.IdNo });
                }

                Cust cust = await context.Cust.Where(x => x.Id_No == req.IdNo).FirstOrDefaultAsync();
                if(cust == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.CUSTOMER_NOT_FOUND, new[] { req.IdNo });
                }

                string transactionCode = CommonConstant.ORDER_NO_PREFIX;

                //generate OrderH
                OrderH newOrderH = new OrderH()
                {
                    OrderNo = await iGenericTrService.GenerateOrderNo(transactionCode),
                    OrderDt = DateTime.Now,
                    CustId = cust.CustId,
                    OrderStat = req.OrderStat
                };

                //Populate OrderD
                decimal TotalAmount = 0;
                var OrderDList = new List<OrderD>();

                foreach (var obj in req.ListOrderDObj)
                {
                    // validasi masing masing order detail
                    if(obj.Qty <= 0 || obj.Price <= 0)
                    {
                        throw new AdInsCustomException(ExceptionConstant.QTY_PRICE_NOT_FOUND, new[] { obj.ProductCode });
                    }

                    if (string.IsNullOrEmpty(obj.ProductCode))
                    {
                        throw new AdInsCustomException(ExceptionConstant.PRODUCT_CODE_NOT_FOUND, new[] { obj.ProductCode });
                    }

                    var product = await context.Product.Where(x => x.ProductCode == obj.ProductCode).FirstOrDefaultAsync();

                    if(product == null)
                    {
                        throw new AdInsCustomException(ExceptionConstant.PRODUCT_NOT_FOUND, new[] { obj.ProductCode });
                    }

                    decimal subTotal = product.Price * obj.Qty;
                    TotalAmount += subTotal;

                    //populate OrderD
                    var orderD = new OrderD()
                    {
                        ProductId = product.ProductId,
                        Qty = obj.Qty,
                        Subtotal = subTotal,
                        Notes = obj.Notes,
                    };
                    OrderDList.Add(orderD);
                }
                newOrderH.TotalAmount = TotalAmount;
                newOrderH.OrderH_Order_D = OrderDList;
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
                ReqByCodeObj reqByCode = new ReqByCodeObj()
                {
                    Code = req.Code
                };
                OrderH orderH = await context.OrderH.Where(x => x.OrderNo == reqByCode.Code).FirstOrDefaultAsync();

                if(orderH == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.ORDER_NO_NOT_FOUND, new[] {reqByCode.Code});
                }

                List<OrderD> listOrderD = await context.OrderD.Where(x => x.OrderHId == orderH.OrderHId).ToListAsync();

                //Remove context 
                context.OrderD.RemoveRange(listOrderD);
                context.OrderH.Remove(orderH);
                // save repository 
                await repository.SaveChangesAsync();

            }

            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
