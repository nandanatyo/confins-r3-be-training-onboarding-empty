using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Foundation.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Order;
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
        private readonly IRepository repository;
        private readonly IProductTrObService iProductTrObService;
        private readonly ICustTrObService iCustTrObService;
        public OrderTrService(TemplateContext context, Func<BaseDbContext, IRepository>
            repository, IProductTrObService productTrObService, 
            IHttpContextAccessor ihttpContextAccessor, ICustTrObService iCustTrObService) : base(ihttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = productTrObService;
            this.iCustTrObService = iCustTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<OrderH> AddOrderHAndOrderD(ReqAddOrderHAndOrderObj req)
        {
            //validasi list order d
            if(req == null || req.ListAddOrderDOBJ == null || !req.ListAddOrderDOBJ.Any())
            {
                throw new Exception("req kosong");
            }

            //kolom id_no harus ada isi
            if (string.IsNullOrWhiteSpace(req.IdNo))
            {
                // throw error
            }

            //validasi cust berdasarkan 
            ReqByCodeObj reqByCodeObj = new ReqByCodeObj()
            {
                code = req.IdNo
            };

            Cust customer = iCustTrObService.GetCustByIdNo(reqByCodeObj).Result;

            if (customer == null)
            {
                throw new Exception("customer kosong");
            }

            //generate order no

            OrderH newOrderH = new OrderH()
            {
                OrderNo = GenerateOrderNo().Result,
                OrderDT = req.OrderDt == DateTime.MinValue ? DateTime.Now : req.OrderDt,
                TotalAmount = 0,
                //OrderStat = CommonConstant.SRVY_ORDER_STAT_NEW,
                //Notes = req.Notes,

            };

            decimal totalAmount = 0;
            foreach(ReqAddOrderDObj orderDObj in req.ListAddOrderDOBJ)
            {
                if (string.IsNullOrWhiteSpace(orderDObj.ProductCode))
                {
                    //throw error
                }
                //validasi qty <= 0
                if (orderDObj.Qty <= 0)
                {
                    //throw error
                }
                ReqByCodeObj reqProductByCode = new ReqByCodeObj()
                {
                    code = orderDObj.ProductCode
                };

                Product product = iProductTrObService.GetProductByCode(reqProductByCode).Result;

                if (product == null) { 
                    //throw error
                }
                decimal subtotal = orderDObj.Qty * product.Price;
                totalAmount += subtotal;

                OrderD newOrderD = new OrderD()
                {
                    ProductId = product.ProductId,
                    Qty = orderDObj.Qty,
                    TotalAmount = subtotal,
                };

                newOrderH.OrderDs.Add(newOrderD);
            }

            newOrderH.TotalAmount = totalAmount;
            await repository.AddAsync(newOrderH);
            await repository.SaveChangesAsync();

            return newOrderH;
            //generate orderD


            //validasi product code tidak boleh kosong
            //generate orderNumber
            //generate orderH
            //save
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<string> GenerateOrderNo()
        {
            const string orderPrefix = "ORD";
            string today = DateTime.UtcNow.ToString("yyyyMMdd");
            int todayInt = int.Parse(today);

            // ambil sequence untuk hari ini
            var ms = await context.MasterSequences
                .FirstOrDefaultAsync(x =>
                    x.SequenceName == "ORDER" &&
                    x.MasterSeqNo == todayInt);

            long nextSequenceNo;

            if (ms == null)
            {
                // pertama kali hari ini
                nextSequenceNo = 1;

                ms = new MasterSequence
                {
                    SequenceName = "ORDER",
                    MasterSeqNo = todayInt,
                    SeqNo = nextSequenceNo
                };

                await context.MasterSequences.AddAsync(ms);
            }
            else
            {
                ms.SeqNo += 1;
                nextSequenceNo = ms.SeqNo;
            }

            await context.SaveChangesAsync();

            return $"{orderPrefix}{today}{nextSequenceNo:D3}";
        }
    }
}
