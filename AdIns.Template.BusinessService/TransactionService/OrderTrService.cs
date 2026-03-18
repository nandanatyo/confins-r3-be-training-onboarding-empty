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
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.Order;
using AdIns.Template.DTO.Response.OrderD;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.Formula.Functions;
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
 
            if ( request.ListOrderDObj == null 
                || !request.ListOrderDObj.Any())
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                {
                    "ListOrderDObj is null"
                });
            }

            foreach(ReqOrderDObj orderDObj in request.ListOrderDObj)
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
            OrderH newOrderH = new OrderH() { 
                CustId = request.CustId,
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
            } catch(Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        public async Task<OrderH> EditOrderHAndOrderD(ReqAddOrderHeaderAndOrderDetailObj request)
        {
            throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
   {
                        "ListOrderDObj"
                    });
            try
            {
                if (request.ListOrderDObj == null
                || !request.ListOrderDObj.Any())
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                    {
                        "ListOrderDObj is null"
                    });
                }
                //if(request.CustId !=)
                //{
                //    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                //    {
                //        "Customer ID is null"
                //    });
                //}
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

                var existingOrder = await context.OrderH.Where(x => x.OrderNo == request.OrderNo).FirstOrDefaultAsync();

                //reapply orderH
                existingOrder.CustId = request.CustId;
                existingOrder.OrderDt = request.OrderDt;
                existingOrder.OrderNo = existingOrder.OrderNo;
                existingOrder.TotalAmount = request.TotalAmount;

                var oldOrderD = await context.OrderD.Where(x => x.OrderHId == existingOrder.OrderHId).ToListAsync();

                //REMOVE ORDER DETAIL + ADD NEW ORDER DETAIL
                context.OrderD.RemoveRange(oldOrderD);

                decimal calculatedTotal = 0;

                List<ReqOrderDObj> listReq = request.ListOrderDObj;

                foreach(ReqOrderDObj newOrderDObj in listReq)
                {
                    ReqByCodeObj reqByCode = new ReqByCodeObj()
                    {
                        Code = newOrderDObj.ProductCode
                    };
                    var currentProduct = await iProductTrObService.GetProductByCode(reqByCode);

                    decimal subTotal = currentProduct.Price * newOrderDObj.Qty;


                    OrderD newOrderD = new OrderD()
                    {
                        ProductId = currentProduct.ProductId,
                        Qty = newOrderDObj.Qty,
                        SubTotal = subTotal,
                        Notes = newOrderDObj.Notes,
                    };
                    existingOrder.OrderDs.Add(newOrderD);
                    calculatedTotal += subTotal;

                    context.OrderD.Add(newOrderD);
                }
                existingOrder.TotalAmount = calculatedTotal;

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
            string datePart = DateTime.Now.ToString("yyMMdd");
            string prefix = "ORD";

            MasterSequence ms = await context.MasterSequence
                .Where(x => x.MasterSeqCode == prefix)
                .FirstOrDefaultAsync();

            int currentSeq;

            if (ms == null)
            {
                currentSeq = 1;
                ms = new MasterSequence
                {
                    SequenceName = prefix,
                    SeqNo = currentSeq + 1, // Siapkan untuk order berikutnya
                    MasterSeqCode = prefix
                };
                await context.AddAsync(ms);
            }
            else
            {
                currentSeq = ms.SeqNo;
                ms.SeqNo += 1; // Gunakan += 1 agar tidak terjebak post-increment
            }

            // Menggunakan currentSeq agar OrderNo mulai dari angka saat ini
            string orderNo = $"{prefix}{datePart}{currentSeq:D3}";

            await repository.SaveChangesAsync(); // Pastikan save changes terpanggil
            return orderNo;
        }
    }
}
