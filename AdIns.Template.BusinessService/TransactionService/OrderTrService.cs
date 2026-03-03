using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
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
        private TemplateContext context;
        private readonly IRepository repository;
        IProductTrObService iProductTrObService;
        ICustTrObService iCustTrObService;

        public OrderTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository,IProductTrObService iProductTrObService, ICustTrObService iCustTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iCustTrObService = iCustTrObService;
        }

        [Decorate(typeof(TransactionHandler))]

        public async Task<OrderH> AddOrderHAndOrderD(ReqAddOrderHAndOrderDObj req)
        {
            // validasi list order d
            if (req == null || req.ListAddOrderDObj == null || !req.ListAddOrderDObj.Any())
            {
                // throw error
            } 
            //  id_no harus ada isi
            if (string.IsNullOrWhiteSpace(req.IdNo))
            {
                // throw error
            }
            // validasi cust berdasarkan id_no
            ReqByCodeObj reqByCodeObj = new ReqByCodeObj()
            {
                Code = req.IdNo
            };
            Cust customer = iCustTrObService.GetCustByIdNo(reqByCodeObj).Result;
            if(customer == null)
            {
                // throw error
            }

            // generate orderH
            OrderH newOrderH = new OrderH()
            {
                // generate OrderNo
                OrderNo = GenerateOrderNo().Result,
                OrderDt = req.OrderDt == DateTime.MinValue? DateTime.Now : req.OrderDt,
                TotalAmount = 0,
                Notes = req.Notes,
                OrderStat = "new",
                CustId = customer.CustId
            };
            //await repository.AddAsync(newOrderH);

            // generate orderD
            decimal totalAmount = 0;
            foreach(ReqAddOrderDObj orderDObj in req.ListAddOrderDObj)
            {
                // validasi product code tidak boleh kosong
                if (string.IsNullOrWhiteSpace(orderDObj.ProductCode))
                {
                     // throw error
                }
                // validasi qty <0
                if(orderDObj.Qty <= 0)
                {
                     // throw error
                }
                // check product
                ReqByCodeObj reqProductByCode = new ReqByCodeObj()
                {
                    Code = orderDObj.ProductCode
                };
                Product product = iProductTrObService.GetProductByProductCode(reqProductByCode).Result;
                if(product == null)
                {
                    // throw error
                }
                decimal subTotal = orderDObj.Qty * product.Price;
                totalAmount += subTotal;
                OrderD newOrderD = new OrderD()
                {
                    ProductId = product.ProductId,
                    Qty = orderDObj.Qty,
                    Subtotal = subTotal,
                    
                    Notes = orderDObj.Notes
                };
                //await repository.AddAsync(newOrderD);
                newOrderH.OrderDs.Add(newOrderD);
            }
            try
            {
                newOrderH.TotalAmount = totalAmount;
                // savechanges async
                await repository.AddAsync(newOrderH);
                await repository.SaveChangesAsync();
                return newOrderH;
            }
            catch (Exception ex)
            {
                throw ex;
            }

           





           
            
        }

        public async Task<string> GenerateOrderNo()
        {
            string todayDate = DateTime.Now.ToString("yyMMdd");
            string orderPrefix = "ORD";

            // baca dari table Master Seq
            MasterSequence ms = await context.MasterSequence.Where(x => x.MasterSeqCode == orderPrefix).FirstOrDefaultAsync();

            int nextSequenceNo;
            if(ms == null)
            {
                // insert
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
                // update
                nextSequenceNo = ms.SeqNo;
            }
            // ORD260302001
            string OrderNo = $"{orderPrefix}{todayDate}{nextSequenceNo: D3}";
            ms.SeqNo = ms.SeqNo + 1;
            await repository.SaveChangesAsync();
            return OrderNo;
        }
    }
}
