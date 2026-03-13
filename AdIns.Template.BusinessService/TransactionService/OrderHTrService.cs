using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.DataAccess.Repository;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Request.OrderH;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Ocsp;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OrderHTrService : BaseService, IOrderHTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IProductTrObService iProductTrObService;
        private readonly ICustTrObService iCustTrObService;
        private readonly IOrderHTrObService iOrderHTrObService;

        public OrderHTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IProductTrObService iProductTrObService,
            ICustTrObService iCustTrObService,
            IOrderHTrObService iOrderHTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iCustTrObService = iCustTrObService;
            this.iOrderHTrObService = iOrderHTrObService;
        }
        //[Decorate(typeof(TransactionHandler))]
        //public async Task<OrderH> AddOrderHAndOrderD(ReqAddOrderHAndOrderDObj req)
        //{
        //    // validasi list order d
        //    if (req.ListOrderDs == null || req.ListOrderDs.ListOrderD == null
        //        || !req.ListOrderDs.ListOrderD.Any())
        //    {
        //        // Throw Error
        //    }
        //    // id_no harus ada isi
        //    if (string.IsNullOrWhiteSpace(req.IdNo))
        //    {
        //        // Throw Error
        //    }
        //    // validasi cust berdasarkan id_no
        //    ReqByCodeObj reqByCode = new ReqByCodeObj()
        //    {
        //        Code = req.IdNo
        //    };
        //    Cust customer = iCustTrObService.GetCustByIdNo(reqByCode).Result;
        //    if (customer == null)
        //    {
        //        // Throw Error
        //    }

        //    // generate orderH
        //    OrderH newOrderH = new OrderH()
        //    {
        //        // generate OrderNo
        //        OrderNo = GenerateOrderNo().Result,
        //        OrderDt = req.OrderDt == DateTime.MinValue ? DateTime.Now : req.OrderDt,
        //        TotalAmount = 0,
        //        OrderStat = CommonConstant.ORDER_STAT_NEW,
        //        Notes = req.Notes,
        //        CustId = req.CustId
        //    };

        //    // generate orderD
        //    decimal totalAmount = 0;
        //    foreach (ReqOrderDObj orderDObj in req.ListOrderDs.ListOrderD)
        //    {
        //        // validasi product code tidak boleh kosong
        //        if (string.IsNullOrWhiteSpace(orderDObj.ProductCode))
        //        {
        //            // THROW ERROR
        //        }

        //        if (orderDObj.Qty <= 0)
        //        {
        //            // THROW ERROR
        //        }

        //        ReqByCodeObj reqProductByCode = new ReqByCodeObj()
        //        {
        //            Code = orderDObj.ProductCode
        //        };
        //        Product product = await iProductTrObService.GetProductByCode(reqProductByCode);
        //        if (product == null)
        //        {
        //            // THROW ERROR
        //        }
        //        decimal subTotal = orderDObj.Qty * product.Price;
        //        totalAmount += subTotal;

        //        OrderD newOrderD = new OrderD()
        //        {
        //            ProductId = product.ProductId,
        //            Qty = orderDObj.Qty,
        //            Subtotal = subTotal,
        //            OrderHId = newOrderH.OrderHId,
        //            ProductCode = orderDObj.ProductCode
        //        };
        //        //await repository.AddAsync(newOrderD);
        //        newOrderH.OrderDs.Add(newOrderD);
        //    }

        //    newOrderH.TotalAmount = totalAmount;

        //    // save changes async
        //    await repository.AddAsync(newOrderH);
        //    await repository.SaveChangesAsync();

        //    return newOrderH;
        //}
        [Decorate(typeof(TransactionHandler))]
        public async Task<OrderH> AddOrderHAndOrderD(ReqAddOrderHAndOrderDObj request)
        {
            // Validasi ListOrderD
            if (request.ListOrderD == null
                || !request.ListOrderD.Any())
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    new[] { "ListOrderDs or ListOrderD is null" });
            }

            // Validasi customer
            ReqByCodeObj reqCust = new ReqByCodeObj()
            {
                Code = request.IdNo
            };

            Cust customer = iCustTrObService.GetCustByIdNo(reqCust).Result;

            if (customer == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    new[] { "Customer tidak ditemukan" });
            }

            try
            {
                OrderH resultOrder;

                ReqByCodeObj reqByCode = new ReqByCodeObj()
                {
                    Code = request.OrderNo
                };

                OrderH orderEdit = iOrderHTrObService.GetOrderHByOrderNo(reqByCode).Result;

                if (orderEdit == null)
                {
                    // generate orderH
                    OrderH newOrder = new OrderH()
                    {
                        OrderNo = GenerateOrderNo().Result,
                        OrderDt = request.OrderDt == DateTime.MinValue ? DateTime.Now : request.OrderDt,
                        TotalAmount = 0,
                        OrderStat = CommonConstant.ORDER_STAT_NEW,
                        Notes = request.Notes,
                        CustId = request.CustId
                    };

                    decimal totalAmount = 0;

                    // generate orderD
                    List<ReqOrderDObj> listReq = request.ListOrderD;

                    foreach (ReqOrderDObj orderDObj in listReq)
                    {
                        ReqByCodeObj reqProduct = new ReqByCodeObj()
                        {
                            Code = orderDObj.ProductCode
                        };

                        Product product = await iProductTrObService.GetProductByCode(reqProduct);

                        if (product == null)
                        {
                            throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                                new[] { $"Product {orderDObj.ProductCode} tidak ditemukan" });
                        }

                        decimal subTotal = orderDObj.Qty * product.Price;
                        totalAmount += subTotal;

                        OrderD newOrderD = new OrderD()
                        {
                            ProductId = product.ProductId,
                            ProductCode = orderDObj.ProductCode,
                            Qty = orderDObj.Qty,
                            Subtotal = subTotal
                        };

                        newOrder.OrderDs.Add(newOrderD);
                    }

                    newOrder.TotalAmount = totalAmount;

                    await repository.AddAsync(newOrder);

                    resultOrder = newOrder;
                }
                else
                {
                    // ====================
                    // EDIT ORDER
                    // ====================

                    orderEdit.OrderDt = request.OrderDt;
                    orderEdit.Notes = request.Notes;
                    orderEdit.CustId = customer.CustId;

                    var existingDetails = context.OrderD
                        .Where(x => x.OrderHId == orderEdit.OrderHId)
                        .ToList();

                    if (existingDetails.Any())
                    {
                        context.OrderD.RemoveRange(existingDetails);
                    }

                    decimal totalAmount = 0;

                    List<ReqOrderDObj> listReq = request.ListOrderD;

                    foreach (ReqOrderDObj orderDObj in listReq)
                    {
                        ReqByCodeObj reqProduct = new ReqByCodeObj()
                        {
                            Code = orderDObj.ProductCode
                        };

                        Product product = await iProductTrObService.GetProductByCode(reqProduct);

                        if (product == null)
                        {
                            throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                                new[] { $"Product {orderDObj.ProductCode} tidak ditemukan" });
                        }

                        decimal subTotal = orderDObj.Qty * product.Price;
                        totalAmount += subTotal;

                        OrderD newOrderD = new OrderD()
                        {
                            ProductId = product.ProductId,
                            ProductCode = orderDObj.ProductCode,
                            Qty = orderDObj.Qty,
                            Subtotal = subTotal,
                            OrderHId = orderEdit.OrderHId
                        };

                        orderEdit.OrderDs.Add(newOrderD);
                    }

                    orderEdit.TotalAmount = totalAmount;

                    resultOrder = orderEdit;
                }

                await repository.SaveChangesAsync();

                return resultOrder;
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

            // baca dari table master sequence
            MasterSequence ms = await context.MasterSequence
                .Where(x => x.MasterSeqCode == orderPrefix)
                .FirstOrDefaultAsync();
            int nextSequenceNo;
            if(ms == null)
            {
                //insert
                nextSequenceNo = 1;
                ms = new MasterSequence()
                {
                    SequenceName = orderPrefix,
                    SeqNo = nextSequenceNo,
                    MasterSeqCode = orderPrefix
                };
                await context.AddAsync(ms);
            }
            else
            {
                //update
                nextSequenceNo = ms.SeqNo;
            }
            string OrderNo = $"{orderPrefix}{todayDate}{nextSequenceNo:D3}";
            ms.SeqNo = ms.SeqNo + 1;
            await repository.SaveChangesAsync();
            return OrderNo;
        }
    }
}
