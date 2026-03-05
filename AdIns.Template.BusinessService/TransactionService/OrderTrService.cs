using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Order;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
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
        private readonly IRepository repository;
        IProductTrObService iProductTrObService;
        ICustTrobService iCustTrobService;

        public OrderTrService(
            TemplateContext context, 
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IProductTrObService iProductTrObService,
            ICustTrobService icustTrobService) :base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iCustTrobService = icustTrobService;
        }

        public async Task<OrderH> AddOrderHAndOrderD(ReqAddOrderHAndOrderDObj req)
        {
            //validasi list order d
            if (req == null || req.ListAddOrderDObj == null ||
                    !req.ListAddOrderDObj.Any())
            {
                //throw error
            }

            //kolom id_no harus ada isi
            if (string.IsNullOrWhiteSpace (req.IdNo))
            {
                //throw error
            }
            //validasi cust berdasarkan id_no
            ReqByCodeObj reqByCodeObj = new ReqByCodeObj()
            {
                Code = req.IdNo
            };
            Cust customer = iCustTrobService.GetCustByIdNo(reqByCodeObj).Result;
            if (customer == null)
            {
                //throw error
            }

            //generate orderH
            OrderH newOrderH = new OrderH()
            {
                //generate orderno
                OrderNo = GenerateOrderNo().Result,
                OrderDt = req.OrderDT == DateTime.MinValue ? DateTime.Now :
                req.OrderDT,
                TotalAmount = 0,
            };
            await repository.AddAsync(newOrderH);

            //generate orderD
            decimal totalAmount = 0;
            foreach(ReqAddOrderDObj orderDObj in req.ListAddOrderDObj)
            {
                //validasi product code tidak bole kosong
                if (string.IsNullOrWhiteSpace(orderDObj.ProductCode))
                {
                    //throw error
                }
                //validasi qty gabole di bwh 0
                if (orderDObj.Qty <= 0)
                {
                    //throw error
                }
                //cek product
                ReqByCodeObj reqProductByCode = new ReqByCodeObj()
                {
                    Code = orderDObj.ProductCode
                };
                ProductObj product = await iProductTrObService
    .GetProductByProductCode(reqProductByCode);
                if (product == null)
                {
                    //throw error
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
            await repository.SaveChangesAsync();
            return newOrderH;
            //savechanges async
        }
        public async Task<string> GenerateOrderNo()
        {
            string todayDate = DateTime.Now.ToString("yyMMdd");
            string orderPrefix = "ORD";

            //baca dr tabel master sequence
            MasterSequence ms = await context.MasterSequence
                .Where(x => x.SequenceCode == orderPrefix)
                .FirstOrDefaultAsync();

            int nextSeqeunceNo;
            if (ms == null)
            {
                nextSeqeunceNo = 1;
                ms = new MasterSequence
                {
                SequenceName = orderPrefix,
                SeqNo = nextSeqeunceNo,
                MasterSeqNo = orderPrefix,
                 };
                await context.AddAsync(ms);
            }
            else
            {
                //update
                nextSeqeunceNo = ms.SeqNo;
            }
            string OrderNo = $"{orderPrefix}{todayDate}{nextSeqeunceNo:D3}";
            ms.SeqNo = nextSeqeunceNo + 1;
            await repository.SaveChangesAsync();
            return OrderNo;
        }
    }
}
