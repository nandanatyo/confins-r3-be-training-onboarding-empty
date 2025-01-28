using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.CustomObj;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Response.Product;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OrderDTrService : BaseService, IOrderDTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IProductTrObService iProductTrObService;
        private readonly ICustTrObService iCustTrObService;
        public OrderDTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IProductTrObService iProductTrObService, ICustTrObService iCustTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iCustTrObService = iCustTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddOrderHAndOrderD(ReqAddOrderHAndOrderDObj request)
        {
            OrderH newOrderH = new OrderH()
            {
                OrderDt = request.OrderDt,
                OrderNo = request.OrderNo,
                TotalAmount = request.TotalAmount,
            };

            if (request.ProductId == 0 || request.Qty <= 0 || request.Subtotal <= 0)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Invalid ProductId, Qty, or Subtotal" });
            }

            var product = await context.Product
                .Where(x => x.ProductId == request.ProductId)
                .FirstOrDefaultAsync();

            if (product == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "ProductId " + request.ProductId });
            }

            OrderD newOrderD = new OrderD()
            {
                OrderHId = newOrderH.OrderHId,
                ProductId = request.ProductId,
                Qty = request.Qty,
                Subtotal = request.Subtotal,
            };

            newOrderH.Order_H_Order_D.Add(newOrderD);
            await repository.AddAsync(newOrderH);
            await repository.SaveChangesAsync();
        }



        public async Task AddOrderAndProduct(ReqAddOrderAndProductObj request)
        {
            //Validasi request
            if (request == null || request.ListAddOrderObj == null || !request.ListAddOrderObj.Any())
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Request atau ListAddOrderObj kosong." });

            foreach (var orderObj in request.ListAddOrderObj)
            {


                var newOrderH = new OrderH
                {
                    OrderNo = "ORD004",
                    OrderDt = orderObj.OrderDt,
                    TotalAmount = 0, 
                    //CustId = newCust.CustId
                };

                await repository.AddAsync(newOrderH);
                await repository.SaveChangesAsync();

                decimal totalAmount = 0;

                //Proses produk dalam order
                foreach (var productOrder in request.ListAddOrderObj)
                {
                    //Ambil data produk
                    var product = await context.Product.FirstOrDefaultAsync(p => p.ProductCode == productOrder.ProductCode);
                    if (product == null)
                        throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"Produk dengan kode {productOrder.ProductCode} tidak ditemukan." });

                    decimal subtotal = productOrder.Qty * product.Price;

                    //OrderD
                    var newOrderD = new OrderD
                    {
                        ProductId = product.ProductId,
                        Qty = productOrder.Qty,
                        Subtotal = subtotal,
                        OrderHId = newOrderH.OrderHId
                    };

                    totalAmount += subtotal;

                    await repository.AddAsync(newOrderD);
                }

                newOrderH.TotalAmount = totalAmount;
            }

            await repository.SaveChangesAsync();
        }

        //public async Task EditOrderAndProduct(ReqAddOrderAndProductObj request)
        //{
        //    //Validasi request
        //    if (request == null || request.ListAddOrderObj == null || !request.ListAddOrderObj.Any())
        //        throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Request atau ListAddOrderObj kosong." });

        //    foreach (var orderObj in request.ListAddOrderObj)
        //    {
        //        //Validasi customer
        //        if (string.IsNullOrWhiteSpace(orderObj.CustFullName))
        //            throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "CustFullName kosong." });

        //        //Cari OrderH berdasarkan OrderNo yang diterima dari request
        //        var existingOrderH = await context.Order_H_Id
        //            .Include(o => o.Order_H_Order_D) 
        //            .FirstOrDefaultAsync(o => o.OrderNo == orderObj.OrderNo);

        //        if (existingOrderH == null)
        //            throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"Order dengan OrderNo {orderObj.OrderNo} tidak ditemukan." });

        //        //Cari Cust berdasarkan CustId yang sudah ada
        //        var existingCust = await context.Cust.FirstOrDefaultAsync(c => c.CustId == existingOrderH.CustId);

        //        if (existingCust == null)
        //            throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"Customer dengan ID {existingOrderH.CustId} tidak ditemukan." });

        //        //Update data customer (misal CustFullName, Dob, IdNo, dsb)
        //        existingCust.CustFullName = orderObj.CustFullName;
        //        existingCust.Dob = orderObj.Dob;
        //        existingCust.IdNo = orderObj.IdNo;

        //        //Hapus data OrderD lama yang terkait dengan OrderH
        //        foreach (var orderD in existingOrderH.Order_H_Order_D)
        //        {
        //            context.Order_D.Remove(orderD);
        //        }

        //        decimal totalAmount = 0;

        //        //Proses produk dalam order
        //        foreach (var productOrder in request.ListAddOrderObj)
        //        {
        //            var product = await context.Product.FirstOrDefaultAsync(p => p.ProductCode == productOrder.ProductCode);
        //            if (product == null)
        //                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"Produk dengan kode {productOrder.ProductCode} tidak ditemukan." });

        //            decimal subtotal = productOrder.Qty * product.Price;

        //            var newOrderD = new OrderD
        //            {
        //                ProductId = product.ProductId,
        //                Qty = productOrder.Qty,
        //                Subtotal = subtotal,
        //                OrderHId = existingOrderH.OrderHId
        //            };

        //            totalAmount += subtotal;

        //            await repository.AddAsync(newOrderD);
        //        }

        //        existingOrderH.TotalAmount = totalAmount;
        //    }

        //    await repository.SaveChangesAsync();
        //}



    }
}
