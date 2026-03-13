using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.order;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.order;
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
            TemplateContext context,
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
            //validasi list order d
            if (req == null || req.ListAddOrderDObj == null ||
                    !req.ListAddOrderDObj.Any())
            {
                //throw error
            }
            //id_no harus ada isi
            if (string.IsNullOrWhiteSpace(req.IdNo))
            {
                //throw error
            }
            //validasi cust berdasarkan id_no
            ReqByCodeObj reqByCodeObj = new ReqByCodeObj()
            {
                code = req.IdNo
            };
            Cust customer = iCustTrObService.GetCustByIdNo(reqByCodeObj).Result;
            if(customer == null)
            {
                //throw error
            }
            //generate orderH
            OrderH newOrderH = new OrderH()
            {
                OrderNo = GenerateOrderNo().Result,
                OrderDt = req.OrderDate == DateTime.MinValue ? DateTime.Now : req.OrderDate,
                TotalAmount = 0,
                CustId = customer.CustId 
            };

            //await repository.AddAsync(newOrderH);
            //generate orderD
            decimal totalAmount = 0;
            foreach(ReqAddOrderDObj orderDObj in req.ListAddOrderDObj)
            {
                //validasi prodcut code
                if (string.IsNullOrWhiteSpace(orderDObj.ProductCode))
                {
                    //throw error
                }
                //validasi qty <0
                if (orderDObj.Qty <= 0)
                {
                    //throw error
                }
                //check product
                ReqByCodeObj reqProductByCode = new ReqByCodeObj()
                {
                    code = orderDObj.ProductCode
                };
                Product product = iProductTrObService.GetProductByProductCode
                    (reqProductByCode).Result;
                if (product == null)
                {
                    //throw error
                }
                decimal subTotal = orderDObj.Qty * product.price;
                totalAmount += subTotal;
                OrderD newOrderD = new OrderD()
                {
                    ProductId = product.ProductId,
                    Qty = orderDObj.Qty,
                    Subtotal = subTotal
                };
                newOrderH.OrderDetails.Add(newOrderD);
            }

            newOrderH.TotalAmount = totalAmount;
            await repository.AddAsync(newOrderH);
            try
            {
                await repository.SaveChangesAsync();
                return newOrderH;
            }
            catch(DbUpdateException ex)
            {
                throw new Exception(ex.InnerException?.Message);
            }
            //generate OrderNo
            
            //validasi product code tidak boleh kosong


            //savechanges async
        }

        public async Task<string> GenerateOrderNo()
        {
            string todayDate = DateTime.Now.ToString("yyMMdd");
            string orderPrefix = "ORD";

            //baca dari table Master Seq
            MasterSequence ms = await context.MasterSequence
                .Where(x=>x.MasterSeqCode == orderPrefix).FirstOrDefaultAsync();

            int nextSequenceNo;
            if (ms == null)
            {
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

        public async Task<ResListOrderDObj> GetOrderDetailsByOrderNo(ReqByCodeObj req)
        {
            ResListOrderDObj res = new ResListOrderDObj();
            var orderData = await (from oh in context.OrderH
                                   join c in context.Cust on oh.CustId equals c.CustId
                                   join od in context.OrderD on oh.OrderHId equals od.OrderHId
                                   join p in context.Product on od.ProductId equals p.ProductId
                                   where oh.OrderNo == req.code
                                   select new
                                   {
                                       oh.OrderDt,
                                       oh.TotalAmount,
                                       oh.OrderHId,
                                       oh.CustId,
                                       p.ProductId,
                                       p.ProductCode,
                                       p.ProductName,
                                       oh.OrderNo,
                                       c.CustName
                                   }).FirstOrDefaultAsync();

            res.OrderDt = orderData.OrderDt;
            res.TotalAmount = orderData.TotalAmount;
            res.OrderHId = orderData.OrderHId;
            res.CustId = orderData.CustId;
            var custo = await context.Cust.Where(x => x.CustId == orderData.CustId).AsNoTracking().FirstOrDefaultAsync();
            res.IdNo = custo.IdNo;
            res.OrderNo = orderData.OrderNo;
            res.CustomerName = orderData.CustName;

            res.ListOrderDObj = await (from od in context.OrderD
                                       join oh in context.OrderH on od.OrderHId equals oh.OrderHId
                                       join c in context.Cust on oh.CustId equals c.CustId
                                       join p in context.Product on od.ProductId equals p.ProductId
                                       where oh.OrderNo == req.code
                                       select new OrderDObj
                                       {
                                           OrderDId = od.OrderDId,
                                           OrderHId = od.OrderHId,
                                           ProductId = p.ProductId,

                                           // Mapping Info Produk (diambil dari Join tabel Product 'p')
                                           ProductCode = p.ProductCode,
                                           ProductName = p.ProductName,
                                           Price = p.price, // Pastikan nama field di entity Product adalah 'price' (huruf kecil/besar)

                                           // Mapping Info Transaksi (diambil dari tabel OrderD 'od')
                                           Qty = od.Qty,
                                           Subtotal = od.Subtotal,
                                           Notes = od.Notes
                                       }).ToListAsync();

            return res;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<OrderH> AddEditOrder(ReqAddOrderHAndOrderDObj req)
        {
            // 1. Validasi awal request
            if (req == null || req.ListAddOrderDObj == null || !req.ListAddOrderDObj.Any())
            {
                throw new Exception("Order details cannot be empty.");
            }

            // 2. Validasi Customer
            ReqByCodeObj reqByCodeObj = new ReqByCodeObj { code = req.IdNo };
            Cust customer = await iCustTrObService.GetCustByIdNo(reqByCodeObj);
            if (customer == null) throw new Exception("Customer not found.");

            OrderH orderH;

            bool isEdit = !string.IsNullOrWhiteSpace(req.OrderNo);
                //req.OrderNo.string(;

            if (isEdit)
            {
                // MODE EDIT: Ambil data lama termasuk detailnya
                orderH = await context.OrderH.Include(x => x.OrderDetails)
                                             .FirstOrDefaultAsync(x => x.OrderNo == req.OrderNo);

                if (orderH == null) throw new Exception("Order not found.");

                // Bersihkan detail lama (Re-entry method)
                context.OrderD.RemoveRange(orderH.OrderDetails);
                orderH.OrderDetails.Clear();

                // Update Header
                orderH.OrderDt = req.OrderDate;
                orderH.CustId = customer.CustId;
            }
            else
            {
                // MODE ADD: Inisialisasi Header baru
                orderH = new OrderH
                {
                    OrderNo = await GenerateOrderNo(),
                    OrderDt = req.OrderDate == DateTime.MinValue ? DateTime.Now : req.OrderDate,
                    CustId = customer.CustId,
                    OrderDetails = new List<OrderD>()
                };
                await repository.AddAsync(orderH);
            }

            // 3. Generate Order Details Baru
            decimal totalAmount = 0;
            foreach (ReqAddOrderDObj orderDObj in req.ListAddOrderDObj)
            {
                if (string.IsNullOrWhiteSpace(orderDObj.ProductCode)) throw new Exception("Product code is required.");
                if (orderDObj.Qty <= 0) throw new Exception("Quantity must be greater than 0.");

                // Check Product
                ReqByCodeObj reqProductByCode = new ReqByCodeObj { code = orderDObj.ProductCode };
                Product product = await iProductTrObService.GetProductByProductCode(reqProductByCode);
                if (product == null) throw new Exception($"Product {orderDObj.ProductCode} not found.");

                decimal subTotal = orderDObj.Qty * product.price;
                totalAmount += subTotal;

                OrderD newOrderD = new OrderD
                {
                    ProductId = product.ProductId,
                    Qty = orderDObj.Qty,
                    Subtotal = subTotal,
                    Notes = orderDObj.Notes ?? "-"
                };

                orderH.OrderDetails.Add(newOrderD);
            }

            orderH.TotalAmount = totalAmount;

            // 4. Save Changes
            try
            {
                await repository.SaveChangesAsync();
                return orderH;
            }
            catch (DbUpdateException ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

    }
}
