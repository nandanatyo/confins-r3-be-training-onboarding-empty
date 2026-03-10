using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.order;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReqByCodeObj = AdIns.Template.DTO.Request.general.ReqByCodeObj;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OrderTrService : BaseService, IOrderTrService
    {
        private TemplateContext context;
        private readonly IRepository repository;
        IProductTrObService iProductTrObService;
        ICustTrObService iCustTrObService;

        public OrderTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IProductTrObService iProductTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
        }


        [Decorate(typeof(TransactionHandler))]
        public async Task<OrderH> AddOrderHandOrderD(ReqAddOrderHAndOrderDObj req)
        {
            // validasi list order d
            if (req == null || req.ListAddOrderDObj == null ||
                !req.ListAddOrderDObj.Any())
            {
                //throw error 
            }
            // kolom id_no harus ada isi
            if (string.IsNullOrWhiteSpace(req.IdNo))
            {

            }
            // validasi customer berdasarkan id _no
            ReqByCodeObj reqByCodeObj = new ReqByCodeObj()
            {
                Code = req.IdNo
            };

            //validasi product code tudak boleh kosong
            Cust customer = iCustTrObService.GetCustByIdNo(reqByCodeObj).Result;
            if (customer == null)
            {
                //throw error
            }

            //generate orderH
            OrderH newOrderH = new OrderH()
            {
                OrderNo = GenerateOrderNo().Result,
                OrderDt = req.OrderDt == DateTime.MinValue ? DateTime.Now : req.OrderDt,
                TotalAmount = 0

            };
            await repository.AddAsync(newOrderH);

            //generate orderD
            decimal totalAmount = 0;
            foreach (ReqAddOrderDObj orderDObj in req.ListAddOrderDObj)
            {
                //validasi product code tidak boleh kosong
                if (string.IsNullOrWhiteSpace(orderDObj.ProductCode))
                {
                    //throw error
                }
                //validasi qty < 0
                if (orderDObj.Qty <= 0)
                {
                    //Throw error
                }
                //check product
                ReqByCodeObj reqProductByCode = new ReqByCodeObj()
                {
                    Code = orderDObj.ProductCode
                };

                Product product = iProductTrObService.
                    GetProductByProductCode(orderDObj.ProductCode).Result;
                if (product == null)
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
                    OrderHId = newOrderH.OrderHId
                };
                await repository.AddAsync(newOrderD);
            }

            newOrderH.TotalAmount = totalAmount;


            await repository.SaveChangesAsync();
            //savechanges async
            return newOrderH;
        }



            public async Task<string> GenerateOrderNo()
            {
                string todayDate = DateTime.Now.ToString("yyMMdd");
                string orderPrefix = "ORD";

                //baca daro table Master Seq
                MasterSequence ms = await context.MasterSequence.Where(x => x.MasterSeqCode == orderPrefix).FirstOrDefaultAsync();

                int nextSequenceNo;
                if(ms == null)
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
                    nextSequenceNo = ms.SeqNo;
                }

                string OrderNo = $"{orderPrefix}{todayDate}{nextSequenceNo: D3}";
                ms.SeqNo = ms.SeqNo + 1;
                await repository.SaveChangesAsync();
                return OrderNo;
                
                
            }
        }
    }

