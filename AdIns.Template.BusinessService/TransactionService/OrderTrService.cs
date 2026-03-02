using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.DataModel.Query;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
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
        private readonly IProductTrObService iProductTrObService;
        private readonly ICustTrObService iCustTrObService;

        public OrderTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IProductTrObService iProductTrObService,
            ICustTrObService iCustTrObService
            ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iCustTrObService = iCustTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task NewOrder(ReqAddOrder request)
        {
            // Cust validation
            ReqByIdObj reqById = new ReqByIdObj() { Id = request.CustId };
            ResCustObj resCust = iCustTrObService.GetCustById(reqById).Result;
            if (resCust == null)
            {
                throw new Exception("CustId: " + reqById.Id.ToString() + " tidak exist");
            }

            // Product validation
            List<ReqAddOrderDObj> listOrderD = request.listOrderD.listOrderDObj;
            foreach (ReqAddOrderDObj orderDObj in listOrderD)
            {
                reqById = new ReqByIdObj() { Id = orderDObj.ProductId };
                ResProductObj resProduct = iProductTrObService.GetProduct(reqById).Result;
                if (resProduct == null)
                {
                    throw new Exception("ProductId: " + orderDObj.ProductId.ToString() + " tidak exist");
                }
            }

            OrderH newOrderH = new OrderH()
            {
                CustId = resCust.CustId,
                OrderNo = new DateTime().ToString("yyyyMMdd"),
                OrderDt = new DateTime()
            };

            decimal totalAmt = 0;
            decimal totalSub = 0;
            foreach (ReqAddOrderDObj orderDObj in listOrderD)
            {
                reqById = new ReqByIdObj() { Id = orderDObj.ProductId };
                ResProductObj resProduct = iProductTrObService.GetProduct(reqById).Result;

                //  TOTAL_AMOUNT calculation
                totalSub = (decimal)resProduct.Price * orderDObj.Qty;
                totalAmt += totalSub;

                OrderD newOrderD = new OrderD()
                {
                    ProductId = orderDObj.ProductId,
                    Qty = orderDObj.Qty,
                    Subtotal = totalSub,
                    ProductName = resProduct.ProductName,
                    Notes = orderDObj.Notes
                };

                newOrderH.OrderDetails.Add(newOrderD);
            }

            newOrderH.TotalAmount = totalAmt;

            try
            {
                await repository.AddAsync(newOrderH);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }
    }
}
