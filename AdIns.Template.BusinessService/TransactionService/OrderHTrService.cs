using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.DataAccess.Repository;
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

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OrderHTrService : BaseService, IOrderHTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IProductTrObService iProductTrObService;
        private readonly IOrderHTrService iOrderHTrService;
        private readonly ICustTrObService iCustTrObService;

        public OrderHTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IOrderHTrService iOrderHTrService,
            IProductTrObService iProductTrObService,
            ICustTrObService iCustTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iOrderHTrService = iOrderHTrService;
            this.iProductTrObService = iProductTrObService;
            this.iCustTrObService = iCustTrObService;
        }
        [Decorate(typeof(TransactionHandler))]
        public async Task<OrderH> AddOrderHAndOrderD(ReqAddOrderHAndOrderDObj req)
        {
            // validasi list order d
            if(req.ListOrderDs == null || req.ListOrderDs.ListOrderD == null 
                || !req.ListOrderDs.ListOrderD.Any()) 
            {
                // Throw Error
            }
            // id_no harus ada isi
            if(string.IsNullOrWhiteSpace(req.IdNo))
            {
                // Throw Error
            }
            // validasi cust berdasarkan id_no
            ReqByCodeObj reqByCode = new ReqByCodeObj()
            {
                Code = req.IdNo
            };
            Cust customer = iCustTrObService.GetCustByIdNo(reqByCode).Result;
            if(customer == null)
            {
                // Throw Error
            }

            // generate orderH
            OrderH newOrderH = new OrderH()
            {
                // generate OrderNo
                OrderNo = GenerateOrderNo().Result,
                OrderDt = req.OrderDt == DateTime.MinValue? DateTime.Now : req.OrderDt,
                TotalAmount = 0,
                OrderStat = CommonConstant.ORDER_STAT_NEW,
                Notes = req.Notes
            };
            await repository.AddAsync(newOrderH);

            // generate orderD
            decimal totalAmount = 0;
            foreach(ReqOrderDObj orderDObj in req.ListOrderDs.ListOrderD)
            {
                // validasi product code tidak boleh kosong
                if (string.IsNullOrWhiteSpace(orderDObj.ProductCode))
                {
                    // THROW ERROR
                }

                if(orderDObj.Qty <= 0)
                {
                    // THROW ERROR
                }

                ReqByCodeObj reqProductByCode = new ReqByCodeObj()
                {
                    Code = orderDObj.ProductCode
                };
                Product product = await iProductTrObService.GetProductByCode(reqProductByCode);
                if(product == null)
                {
                    // THROW ERROR
                }
                decimal subTotal = orderDObj.Qty * product.Price;
                totalAmount += subTotal;

                OrderD newOrderD = new OrderD()
                {
                    ProductId = product.ProductId,
                    Qty = orderDObj.Qty,
                    Subtotal = subTotal,
                    OrderHId = newOrderH.OrderHId
                };
                await repository.AddAsync(newOrderD);
            }

            newOrderH.TotalAmount = totalAmount;

            // save changes async
            await repository.SaveChangesAsync();

            return newOrderH;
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
