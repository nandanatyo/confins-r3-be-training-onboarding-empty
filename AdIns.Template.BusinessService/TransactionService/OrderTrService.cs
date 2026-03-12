using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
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

        public OrderTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository>repository, IProductTrObService iProductTrObService,
            ICustTrObService iCustTrObService)
            : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iCustTrObService = iCustTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Order_H> AddOrderHAndOrderD(ReqAddOrderHAndOrderDObj req)
        {
            // Validasi List Order D
            if (req == null || req.ListOrderDObjs == null || !req.ListOrderDObjs.Any())
            {
               // throw error
            }
            // ID no harus ada isi
            if (string.IsNullOrWhiteSpace(req.IdNo))
            { 
                //Throw error
            }

            // Validasi Cust berdasarkan id_no
            ReqByCodeObj reqByCodeObj = new ReqByCodeObj()
            {
                code = req.IdNo
            };

            // Generate Order h
            Order_H newOrderH = new Order_H()
            {
                OrderNo = GenerateOrderNo().Result,
                OrderDt = req.OrderDt == DateTime.MinValue ? DateTime.Now : req.OrderDt,
                TotalAmount = 0,
                OrderStat = CommonConstant.ORDER_STAT_NEW,
                Notes = req.Notes,
                CustId = req.CustId
            };

            // Generate Order D
            decimal totalAmount = 0;
            foreach (ReqAddOrderDObj orderDObj in req.ListOrderDObjs)
            {
                // Validadi product code tidak boleh ksoong
                if (string.IsNullOrWhiteSpace(orderDObj.ProductCode))
                {
                    // throw
                }
                // Validasi qty < 0
                if(orderDObj.Qty < 0)
                {
                    //Throw
                }
                ReqByCodeObj reqProductByCode = new ReqByCodeObj()
                {
                    code = orderDObj.ProductCode
                };
                Product product = iProductTrObService.GetProductByProductCode(reqProductByCode).Result;
                if(product == null)
                {
                    // throw
                }
                decimal subTotal = orderDObj.Qty * product.Price;
                totalAmount += subTotal;
                Order_D  newOrderD = new Order_D()
                {
                    ProductId = product.ProductId,
                    Qty = orderDObj.Qty,
                    Subtotal = orderDObj.Subtotal,
                    OrderHId = newOrderH.OrderHId,
                    Notes = orderDObj.notes
                };
                newOrderH.OrderDs.Add(newOrderD);
            }
            newOrderH.TotalAmount = totalAmount;

            // Save changes async
            await repository.AddAsync(newOrderH);
            await repository.SaveChangesAsync();
            return newOrderH;
        }

        // Generate Order Number
        public async Task<string> GenerateOrderNo()
        {
            string todayDate = DateTime.Now.ToString("yyMMdd");
            string orderPrefix = "ORD";
            // Baca dari table mastersequence
            Master_Sequence ms = await context.Master_Sequence.Where(x => x.MasterSeqCode == orderPrefix).FirstOrDefaultAsync();
            int nextSequenceNo;
            if(ms == null)
            {
                // insert
                nextSequenceNo = 1;
                ms = new Master_Sequence
                {
                    SequenceName = orderPrefix,
                    SeqNo = nextSequenceNo,
                    MasterSeqCode = orderPrefix
                };
                await context.AddAsync(ms);
            } else
            {
                // update
                nextSequenceNo = ms.SeqNo;
            }
            string OrderNo = $"{orderPrefix}{todayDate}{nextSequenceNo:D3}";
            ms.SeqNo = ms.SeqNo + 1;
            await repository.SaveChangesAsync();
            return OrderNo;
        }
    }
}
