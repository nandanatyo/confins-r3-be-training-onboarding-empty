using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Request.OrderH;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.OrderH;
using AdIns.Template.DTO.Response.Product;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OrderHTrService : BaseService, IOrderHTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IOrderHTrObService iOrderHTrObService;
        private readonly IProductTrObService iProductTrObService;

        public OrderHTrService(TemplateContext context, 
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IOrderHTrObService iOrderHTrObService,
            IProductTrObService iProductTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iOrderHTrObService = iOrderHTrObService;
            this.iProductTrObService = iProductTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddOrderH(ReqAddOrderHAndOrderDObj request)
        {
            decimal totalAmount = 0;

            if(request.orderD == null || request.orderD.orderD == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    new[] {"OrderD is not found"});
            }


            string orderNo = await iOrderHTrObService.GenerateOrderNo();
            OrderH newOrderH = new OrderH()
            {
                CustId = request.CustId,
                TotalAmout = request.TotalAmout,
                OrderDate = request.OrderDate == DateTime.MinValue? DateTime.Now : request.OrderDate,
                OrderNo = orderNo
            };

            List<ReqOrderDObj> listRequest = request.orderD.orderD;
            foreach (ReqOrderDObj reqOrderD in listRequest)
            {
                ReqByIdObj reqByIdObj = new ReqByIdObj()
                {
                    id = reqOrderD.ProductId
                };

                ResProductObj productExists = iProductTrObService.GetProductById(reqByIdObj).Result;
                if (productExists == null) 
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                        new[] {"Product is not found"});
                }

                OrderD newOrderD = new OrderD()
                {
                    ProductId = reqOrderD.ProductId,
                    Qty = reqOrderD.Qty,
                    Notes = reqOrderD.Notes,
                    OrderHId = newOrderH.OrderHId
                };

                newOrderD.SubTotal = newOrderD.Qty * productExists.Price;
                totalAmount += newOrderD.SubTotal;
                newOrderH.OrderDs.Add(newOrderD);
            }

            if (totalAmount != newOrderH.TotalAmout)
            {
                throw new AdInsCustomException(ExceptionConstant.VALUES_NOT_MATCH,
                    new[] {"Total Amount doesn't match"});
            }

            try
            {
                await repository.AddAsync(newOrderH);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex) 
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}
