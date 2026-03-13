using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DTO.Request.Order.OrderH;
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
using AdIns.Template.DTO.Request.Order.OrderD;
using AdIns.Template.DTO.Response.Order;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OrderTrService : BaseService, IOrderTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IProductTrObService iProductTrObService;
        private readonly IOrderTrObService iOrderTrObService;
        private readonly ICustTrObService iCustTrObService;

        public OrderTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository, 
            IProductTrObService iProductTrObService, IOrderTrObService iOrderTrObService, 
            ICustTrObService iCustTrObService, IHttpContextAccessor ContextAncessor) 
            : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iOrderTrObService = iOrderTrObService;
            this.iCustTrObService = iCustTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<OrderH> AddEditOrderHAndOrderD(ReqAddEditOrderHAndOrderDObj req)
        {
            if(req == null || req.ListAddOrderObj == null || !req.ListAddOrderObj.Any())
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                {
                    "Payload is empty"
                });
            }
            if (string.IsNullOrWhiteSpace(req.IdNo))
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                {
                    "Id No is empty"
                });
            }
            ReqByCodeObj reqCode = new()
            {
                Code = req.IdNo
            };
            Cust cust = await iCustTrObService.GetCustByIdNo(reqCode);
            if(cust == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                    {
                        "Customer not found"
                    });
            }
            OrderH orderH = new OrderH();

            if (!string.IsNullOrWhiteSpace(req.OrderNo))
            {
                orderH = await iOrderTrObService.GetOrderHByOrderNo(new ReqByCodeObj
                {
                    Code = req.OrderNo
                }); ;
                if(orderH == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                    {
                        "Order not found"
                    });
                }
                orderH.OrderDt = req.OrderDt;
                orderH.CustId = cust.CustId;
                List<OrderD> orderDs = await iOrderTrObService.GetListOrderDByOrderHId(new ReqByIdObj
                {
                    Id = orderH.OrderHId
                });
                List<object> oldDetails = orderDs.Cast<object>().ToList();
                repository.RemoveRange(oldDetails);
                await populateOrderD(orderH, req);
            }
            else
            {
                orderH = new()
                {
                    CustId = cust.CustId,
                    OrderNo = await generateOrderNo(),
                    TotalAmount = 0,
                    OrderDt = req.OrderDt == DateTime.MinValue ? DateTime.Now : req.OrderDt,
                    OrderStat = CommonConstant.ORDER_STAT_NEW,
                    Notes = ""
                };
                await populateOrderD(orderH, req);
                await repository.AddAsync(orderH);
            }
            try
            {
                await repository.SaveChangesAsync();
                return orderH;
            }catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }

        private async Task populateOrderD(OrderH orderH, ReqAddEditOrderHAndOrderDObj req)
        {
            decimal totalAmount = 0;
            foreach (ReqOrderDObj orderD in req.ListAddOrderObj)
            {
                if (string.IsNullOrWhiteSpace(orderD.ProductCode))
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                    {
                        "Product code missing"
                    });
                }
                if (orderD.Qty <= 0)
                {
                    throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, new[] { "Quantity must > 0" });
                }
                ReqByCodeObj reqProdCode = new()
                {
                    Code = orderD.ProductCode
                };
                Product existingProduct = await iProductTrObService.GetProductByCode(reqProdCode);
                if (existingProduct == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                    {
                        "Product not found"
                    });
                }
                totalAmount += orderD.Qty * existingProduct.Price;
                OrderD orderDNew = new()
                {
                    ProductId = existingProduct.ProductId,
                    Qty = orderD.Qty,
                    Subtotal = orderD.Qty * existingProduct.Price,
                    Notes = ""
                };
                orderH.OrderDs.Add(orderDNew);
            }
            orderH.TotalAmount = totalAmount;
        }

        private async Task<string> generateOrderNo()
        {
            string todayDate = DateTime.Now.ToString("yyMMdd");
            string prefix = "ORD";
            MasterSequence ms = await context.MasterSequence.Where(x => x.MasterSeqCode == prefix).FirstOrDefaultAsync();
            int nextSequenceNo;
            if(ms == null)
            {
                nextSequenceNo = 1;
                ms = new()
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
            ms.SequenceNo++;
            string OrderNo = $"{prefix}{todayDate}{nextSequenceNo:D3}";
            await repository.SaveChangesAsync();
            return OrderNo;
        }
    }
}
