using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Request.OrderH;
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
        private readonly IRepository repository;
        IProductTrObService iProductTrObService;
        ICustTrObService iCustTrObService;

        public OrderTrService(
            TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IProductTrObService iProductTrObService
            ):base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iCustTrObService = iCustTrObService;
        }

        [Decorate(typeof(TransactionHandler))]

        public async Task<OrderH> AddOrderHAndOrderD(ReqAddOrderHAndOrderDObj req)
        {
            if(req==null || req.ListAddOrderDObj == null || !req.ListAddOrderDObj.Any())
            {
                //throw
            }

            if (string.IsNullOrWhiteSpace(req.IdNo))
            {
                //throw
            }
            ReqByCodeObj reqByCodeObj = new ReqByCodeObj()
            {
                code = req.IdNo
            };
            Cust customer = iCustTrObService.GetCustByIdNo(reqByCodeObj).Result;
            if (customer == null)
            {
                //throw
            }

            OrderH newOrderH = new OrderH()
            {
                OrderNo = GenerateOrderNo().Result,
                OrderDT = req.OrderDt == DateTime.MinValue ? DateTime.Now : req.OrderDt,
                TotalAmount = 0,
                //OrderStat = CommonConstant.ORDER_STAT_NEW,
                //Notes = req.Notes,
            };

            decimal totalAmount = 0;
            foreach(ReqAddOrderDObj orderDObj in req.ListAddOrderDObj)
            {
                if (string.IsNullOrWhiteSpace(orderDObj.ProductCode))
                {
                    //throw
                }
                if(orderDObj.Qty <= 0)
                {
                    //throw error
                }

                //check product
                ReqByCodeObj reqProductByCode = new ReqByCodeObj()
                {
                    code = orderDObj.ProductCode
                };

                Product product = iProductTrObService.GetProductByCode(reqByCodeObj).Result;
                if (product == null)
                {
                    //throw error
                }
                decimal subTotal = orderDObj.Qty * product.Price;
                totalAmount += subTotal;
                OrderD newOrderD = new OrderD()
                {
                    ProductID = product.ProductId,
                    Qty = orderDObj.Qty,
                    Subtotal = subTotal,
                    OrderHID = newOrderH.OrderHId
                };
                await repository.AddAsync(newOrderD);
            }

            newOrderH.TotalAmount = totalAmount;
            await repository.SaveChangesAsync();
            return newOrderH;
        }

        public async Task<string> GenerateOrderNo()
        {
            string todayDate = DateTime.Now.ToString("yyMMdd");
            string orderPrefix = "ORD";

            //baca dari table Master Sequence
            MasterSequence ms = await context.MasterSequence.Where(x => x.MasterSeqCode == orderPrefix).FirstOrDefaultAsync();
            int nextSequenceNo;
            if (ms == null)
            {
                //insert
                nextSequenceNo = 1;
                ms = new MasterSequence
                {
                    SequenceName = orderPrefix,
                    SeqNo = nextSequenceNo,
                    MasterSeqCode = orderPrefix,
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
