using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Order;
using AdIns.Template.DTO.Request.OrderH;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.Product;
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
        public OrderTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
             Func<BaseDbContext, IRepository> repository,
             IProductTrObService iProductTrObService,
             ICustTrObService iCustTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iCustTrObService = iCustTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<OrderH> AddOrderHAndOrderD(ReqAddOrderHAndOrderDObj req)
        {
            try
            {
                //validasi list order d (kalo gk ada, throw error)
                if (req == null || req.ListAddOrderDObj == null || !req.ListAddOrderDObj.Any())
                {
                    throw new Exception("Request is null");
                }

                //validasi id_no harus ada isinya
                if (string.IsNullOrWhiteSpace(req.IdNo))
                {
                    //throw error
                }

                //validasi customer berdasarkan id_no
                ReqByCodeObj reqByCodeObj = new ReqByCodeObj()
                {
                    code = req.IdNo
                };

                Cust cust = iCustTrObService.GetCustByIdNo(reqByCodeObj).Result;
                if (cust == null)
                {
                    //throw error
                }

                OrderH newOrderH = new OrderH();
                //generate order h
                try
                {
                    OrderH tada = new OrderH()
                    {
                        //generate order no
                        OrderNo = GenerateOrderNo().Result,
                        OrderDt = req.OrderDt == DateTime.MinValue ? DateTime.Now : req.OrderDt,
                        TotalAmount = 0,
                        //OrderStat = CommonConstant.ORDER_STAT_NEW,
                        //Notes = req.Notes,
                    };
                } catch (Exception ex)
                {
                    throw ex.InnerException;
                }
                

                //OrderH newOrderH = new OrderH();
                //newOrderH.OrderNo = GenerateOrderNo().Result;
                //newOrderH.OrderDt = req.OrderDt == DateTime.MinValue ? DateTime.Now : req.OrderDt;
                //newOrderH.TotalAmount = 0;
                //newOrderH.Notes = req.Notes;
                //await repository.AddAsync(newOrderH);


                //generate order d
                decimal totalAmount = 0;
                foreach (ReqAddOrderDObj orderDObj in req.ListAddOrderDObj)
                {
                    //validasi product code gaboleh kosong
                    if (string.IsNullOrWhiteSpace(orderDObj.ProductCode))
                    {
                        //throw error
                    }
                    //validasi qty tidak dibawah 0
                    if (orderDObj.Qty <= 0)
                    {
                        //throw error
                    }
                    //check product (baca data)
                    ReqByCodeObj reqProductByCode = new ReqByCodeObj()
                    {
                        code = orderDObj.ProductCode
                    };

                    ResProductObj product = iProductTrObService.GetProductByProductCode(reqProductByCode).Result;

                    if (product == null)
                    {
                        //throw error
                    }
                    decimal subTotal = orderDObj.Qty * product.Price;
                    totalAmount = totalAmount + subTotal;

                    OrderD newOrderD = new OrderD()
                    {
                        ProductId = product.ProductId,
                        Qty = orderDObj.Qty,
                        OrderHId = newOrderH.OrderHId
                    };
                    newOrderH.OrderDs.Add(newOrderD);

                }

                newOrderH.TotalAmount = totalAmount;
                await repository.AddAsync(newOrderH);

                //save changes
                await repository.SaveChangesAsync();

                return newOrderH;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }
        // generate order number
        public async Task<string> GenerateOrderNo()
        {
            string todayDate = DateTime.Now.ToString("yyMMdd");
            string orderPrefix = "ORD";

            //baca dari table master sequence
            MasterSequence ms = await context.MasterSequence
                .Where(x => x.MasterSeqCode == orderPrefix).FirstOrDefaultAsync();

            int nextSequenceNo;
            if (ms == null)
            {
                //insert
                nextSequenceNo = 1;
                ms = new MasterSequence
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
                nextSequenceNo = ms.SeqNo + 1;
            }
            string OrderNo = $"{orderPrefix}{todayDate}{nextSequenceNo:D3}";

            ms.SeqNo = ms.SeqNo + 1;
            await repository.SaveChangesAsync();

            return OrderNo;
        }
    }
}