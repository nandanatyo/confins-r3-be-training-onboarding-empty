using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Prototype.BusinessService.Journal;
using AdIns.Prototype.DTO.CustomObj.Journal;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.CustomObj;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.OrderD;
using AdIns.Template.DTO.Response.Product;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using NPOI.POIFS.Properties;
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
        private readonly IOrderDTrObService iOrderDTrObService;
        private readonly IOrderHTrObService iOrderHTrObService;
        private readonly ICustTrService iCustTrService;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;
        private readonly JournalTrService jrService;
        public OrderDTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IProductTrObService iProductTrObService, ICustTrObService iCustTrObService, IOrderDTrObService iOrderDTrObService, IOrderHTrObService iOrderHTrObService, ICustTrService iCustTrService, IIntegrationService iIntegrationService, IConfiguration iConfiguration, JournalTrService jrService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iCustTrObService = iCustTrObService;
            this.iOrderDTrObService = iOrderDTrObService;
            this.iOrderHTrObService = iOrderHTrObService;
            this.iCustTrService = iCustTrService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
            this.jrService = jrService;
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

            Product product = await context.Product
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

        //AddOrderAndProduct
        [Decorate(typeof(TransactionHandler))]
        public async Task<OrderH> AddOrderAndProduct(ReqAddOrderAndProductObj request)
        {
            try
            {
                if (request == null || request.ListAddOrderObj == null || !request.ListAddOrderObj.Any())
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Request atau ListAddOrderObj kosong." });

                if (string.IsNullOrWhiteSpace(request.IdNo))
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "IdNo tidak boleh kosong." });

                //Cari customer berdasarkan IdNo 
                Cust customer = await context.Cust
                                           .Where(c => c.IdNo.ToLower() == request.IdNo.ToLower())
                                           .FirstOrDefaultAsync();

                if (customer == null)
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"Customer dengan IdNo {request.IdNo} tidak ditemukan." });

                //Generate OrderH
                OrderH newOrderH = new OrderH
                {
                    OrderNo = await iOrderDTrObService.GenerateOrderNo(),
                    OrderDt = request.OrderDt == DateTime.MinValue ? DateTime.Now : request.OrderDt,
                    TotalAmount = 0,
                    CustId = customer.CustId,
                    OrderStat = CommonConstant.ORD_STAT_NEW,
                    Notes = CommonConstant.ORD_NOTES_NEW,
                };

                await repository.AddAsync(newOrderH);
                await repository.SaveChangesAsync();

                decimal totalAmount = 0;

                foreach (ReqAddOrderObj orderObj in request.ListAddOrderObj)
                {
                    if (string.IsNullOrWhiteSpace(orderObj.ProductCode))
                        throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "ProductCode tidak boleh kosong." });

                    if (orderObj.Qty <= 0)
                        throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Qty harus berupa angka positif." });

                    Product product = await context.Product
                                              .Where(p => p.ProductCode.ToLower() == orderObj.ProductCode.ToLower())
                                              .FirstOrDefaultAsync();

                    //if (product.Stock < orderObj.Qty)
                    //    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    //        new[] { $"Stok untuk produk {orderObj.ProductCode} tidak mencukupi. Stok tersedia: {product.Stock}" });

                    if (product == null)
                        throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"Produk dengan kode {orderObj.ProductCode} tidak ditemukan." });

                    decimal subtotal = orderObj.Qty * product.Price;
                    totalAmount += subtotal;

                    OrderD newOrderD = new OrderD
                    {
                        ProductId = product.ProductId,
                        Qty = orderObj.Qty,
                        Subtotal = subtotal,
                        OrderHId = newOrderH.OrderHId
                    };

                    await repository.AddAsync(newOrderD);
                }

                newOrderH.TotalAmount = totalAmount;
                await repository.SaveChangesAsync();

                return newOrderH;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in AddOrderAndProduct: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        //[Decorate(typeof(TransactionHandler))]
        //public async Task AddOrderAndProduct(ReqAddOrderAndProductObj request)
        //{
        //    try
        //    {
        //        if (request == null || request.ListAddOrderObj == null || !request.ListAddOrderObj.Any())
        //            throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Request atau ListAddOrderObj kosong." });

        //        if (string.IsNullOrWhiteSpace(request.IdNo))
        //            throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "IdNo tidak boleh kosong." });

        //        // Cari customer berdasarkan IdNo 
        //        var customer = await context.Cust
        //                                    .Where(c => c.IdNo.ToLower() == request.IdNo.ToLower())
        //                                    .FirstOrDefaultAsync();

        //        if (customer == null)
        //            throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"Customer dengan IdNo {request.IdNo} tidak ditemukan." });

        //        // Generate OrderH tanpa memanggil SaveChangesAsync langsung
        //        var newOrderH = new OrderH
        //        {
        //            OrderNo = await iOrderDTrObService.GenerateOrderNo(),
        //            OrderDt = request.OrderDt == DateTime.MinValue ? DateTime.Now : request.OrderDt,
        //            TotalAmount = 0,
        //            CustId = customer.CustId
        //        };

        //        await repository.AddAsync(newOrderH);

        //        decimal totalAmount = 0;
        //        var orderDetails = new List<OrderD>();

        //        foreach (var orderObj in request.ListAddOrderObj)
        //        {
        //            if (string.IsNullOrWhiteSpace(orderObj.ProductCode))
        //                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "ProductCode tidak boleh kosong." });

        //            if (orderObj.Qty <= 0)
        //                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Qty harus berupa angka positif." });

        //            var product = await context.Product
        //                                      .Where(p => p.ProductCode.ToLower() == orderObj.ProductCode.ToLower())
        //                                      .FirstOrDefaultAsync();

        //            if (product == null)
        //                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"Produk dengan kode {orderObj.ProductCode} tidak ditemukan." });

        //            if (product.Stock < orderObj.Qty)
        //                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
        //                    new[] { $"Stok untuk produk {orderObj.ProductCode} tidak mencukupi. Stok tersedia: {product.Stock}" });

        //            decimal subtotal = orderObj.Qty * product.Price;
        //            totalAmount += subtotal;

        //            orderDetails.Add(new OrderD
        //            {
        //                ProductId = product.ProductId,
        //                Qty = orderObj.Qty,
        //                Subtotal = subtotal,
        //                OrderH = newOrderH  // Tidak perlu set OrderHId, cukup assign object OrderH
        //            });
        //        }

        //        // Tambahkan semua detail order ke dalam context sebelum SaveChangesAsync
        //        await repository.AddRangeAsync(orderDetails);

        //        // Update total amount sebelum commit perubahan
        //        newOrderH.TotalAmount = totalAmount;

        //        // Hanya satu kali SaveChangesAsync di akhir
        //        await repository.SaveChangesAsync();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Error in AddOrderAndProduct: {ex.InnerException?.Message ?? ex.Message}");
        //    }
        //}


        //EditOrderAndProduct
        [Decorate(typeof(TransactionHandler))]
        public async Task EditOrderAndProduct(ReqAddOrderAndProductObj request)
        {
            try
            {
                //Validasi request
                if (request == null || request.ListAddOrderObj == null || !request.ListAddOrderObj.Any())
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Request atau ListAddOrderObj kosong." });

                if (string.IsNullOrWhiteSpace(request.OrderNo))
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "OrderNo tidak boleh kosong." });

                if (string.IsNullOrWhiteSpace(request.IdNo))
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "IdNo tidak boleh kosong." });

                //Cari Order berdasarkan OrderNo
                OrderH existingOrderH = await context.OrderH
                                                  .Where(o => o.OrderNo == request.OrderNo)
                                                  .FirstOrDefaultAsync();

                if (existingOrderH == null)
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"Order dengan OrderNo {request.OrderNo} tidak ditemukan." });

                //Cari customer berdasarkan IdNo
                Cust customer = await context.Cust
                                           .Where(c => c.IdNo.ToLower() == request.IdNo.ToLower())
                                           .FirstOrDefaultAsync();

                if (customer == null)
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"Customer dengan IdNo {request.IdNo} tidak ditemukan." });

                //Update OrderH
                existingOrderH.OrderDt = request.OrderDt == DateTime.MinValue ? existingOrderH.OrderDt : request.OrderDt;
                existingOrderH.TotalAmount = 0;
                existingOrderH.CustId = customer.CustId;
                existingOrderH.OrderStat = request.OrderStat;
                existingOrderH.Notes = request.Notes;

                List<OrderD> existingOrderD = await context.OrderD.Where(d => d.OrderHId == existingOrderH.OrderHId).ToListAsync();
                context.OrderD.RemoveRange(existingOrderD);
                await context.SaveChangesAsync();

                decimal totalAmount = 0;

                foreach (ReqAddOrderObj orderObj in request.ListAddOrderObj)
                {
                    if (string.IsNullOrWhiteSpace(orderObj.ProductCode))
                        throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "ProductCode tidak boleh kosong." });

                    if (orderObj.Qty <= 0)
                        throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Qty harus berupa angka positif." });

                    Product product = await context.Product
                                              .Where(p => p.ProductCode.ToLower() == orderObj.ProductCode.ToLower())
                                              .FirstOrDefaultAsync();

                    if (product == null)
                        throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"Produk dengan kode {orderObj.ProductCode} tidak ditemukan." });

                    decimal subtotal = orderObj.Qty * product.Price;
                    totalAmount += subtotal;

                    OrderD newOrderD = new OrderD
                    {
                        ProductId = product.ProductId,
                        Qty = orderObj.Qty,
                        Subtotal = subtotal,
                        OrderHId = existingOrderH.OrderHId
                    };

                    await repository.AddAsync(newOrderD);
                }

                existingOrderH.TotalAmount = totalAmount;
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in EditOrderAndProduct: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task UpdateOrderNotesAndStat(ReqUpdateOrderNotesAndStatObj req)
        {
            ReqByIdObj reqById = new ReqByIdObj
            {
                Id = req.OrderHId
            };

            OrderH orderH = await iOrderHTrObService.GetOrder_HByOrder_HId(reqById);

            if (orderH == null)
            {
                throw new AdInsCustomException(ExceptionConstant.ID_NOT_FOUND);
            }

            orderH.Notes = req.Notes;
            orderH.OrderStat = req.OrderStat;

            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task UpdateOrderNotesAndStatRFA(ReqByIdObj req)
        {
            OrderH orderH = await iOrderHTrObService.GetOrder_HByOrder_HId(req);

            if (orderH == null)
            {
                throw new AdInsCustomException(ExceptionConstant.ID_NOT_FOUND);
            }

            orderH.Notes = CommonConstant.ORD_NOTES_READY_FOR_APPROVAL;
            orderH.OrderStat = CommonConstant.ORD_STAT_READY_FOR_APPROVAL;

            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddOrderFood(ReqOrderFoodObj req)
        {
            OrderConsumables orderFood = new OrderConsumables()
            {
                CustName = req.CustName,
                ConsumablesName = req.OrderedFood
            };

            await repository.AddAsync(orderFood);
            await repository.SaveChangesAsync();

        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddOrderDrink(ReqOrderDrinkObj req)
        {

            OrderConsumables orderDrink = new OrderConsumables()
            {
                CustName = req.CustName,
                ConsumablesName = req.OrderedDrink
            };

            await repository.AddAsync(orderDrink);
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddOrder(ReqAddEditOrderObj req)
        {

            if (string.IsNullOrWhiteSpace(req.IdNo))
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            ReqByIdNoObj reqByIdNoObj = new ReqByIdNoObj()
            {
                IdNo = req.IdNo,
            };


            Cust cust = await iCustTrObService.GetCustByCustIdNo(reqByIdNoObj);

            if (cust == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            OrderH newOrderH = new OrderH
            {
                OrderNo = await iOrderDTrObService.GenerateOrderNo(),
                OrderDt = req.OrderDt == DateTime.MinValue ? DateTime.Now : req.OrderDt,
                TotalAmount = 0,
                CustId = cust.CustId,
                OrderStat = CommonConstant.ORD_STAT_NEW,
                Notes = req.Notes,
            };

            decimal totalAmount = 0;

            foreach (ReqProductOrderObj orderObj in req.ListProductOrderObj)
            {

                ReqByCodeObj reqByCodeObj = new ReqByCodeObj()
                {
                    Code = orderObj.ProductCode
                };

                Product product = await iProductTrObService.GetProductByProductCode(reqByCodeObj);

                if (product.Stock < orderObj.Qty)
                {
                    throw new AdInsCustomException(ExceptionConstant.STOCK_NOT_ENOUGH);
                }

                if (product == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
                }

                decimal subtotal = orderObj.Qty * product.Price;
                totalAmount += subtotal;

                OrderD newOrderD = new OrderD
                {
                    ProductId = product.ProductId,
                    Qty = orderObj.Qty,
                    Subtotal = subtotal,
                    OrderHId = newOrderH.OrderHId
                };

                newOrderH.Order_H_Order_D.Add(newOrderD);
            }
            newOrderH.TotalAmount = totalAmount;
            await repository.AddAsync(newOrderH);
            await repository.SaveChangesAsync();

            ReqByOrderDataObj reqOrderData = new ReqByOrderDataObj()
            {
                OrderHId = newOrderH.OrderHId,
                CustFullName = cust.CustFullName
            };

            await iIntegrationService.AddShippingThroughIntegration(reqOrderData);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddOrderHAndOrderD(ReqAddEditOrderObj req)
        {
            //Add Order
            if (string.IsNullOrWhiteSpace(req.IdNo))
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            ReqByIdNoObj reqByIdNoObj = new ReqByIdNoObj()
            {
                IdNo = req.IdNo,
            };


            Cust cust = await iCustTrObService.GetCustByCustIdNo(reqByIdNoObj);

            if (cust == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            OrderH newOrderH = new OrderH
            {
                OrderNo = await iOrderDTrObService.GenerateOrderNo(),
                OrderDt = req.OrderDt == DateTime.MinValue ? DateTime.Now : req.OrderDt,
                TotalAmount = 0,
                CustId = cust.CustId,
                OrderStat = CommonConstant.ORD_STAT_NEW,
                Notes = req.Notes,
            };

            decimal totalAmount = 0;

            foreach (ReqProductOrderObj orderObj in req.ListProductOrderObj)
            {

                ReqByCodeObj reqByCodeObj = new ReqByCodeObj()
                {
                    Code = orderObj.ProductCode
                };

                Product product = await iProductTrObService.GetProductByProductCode(reqByCodeObj);

                if (product.Stock < orderObj.Qty)
                {
                    throw new AdInsCustomException(ExceptionConstant.STOCK_NOT_ENOUGH);
                }

                if (product == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
                }

                decimal subtotal = orderObj.Qty * product.Price;
                totalAmount += subtotal;

                OrderD newOrderD = new OrderD
                {
                    ProductId = product.ProductId,
                    Qty = orderObj.Qty,
                    Subtotal = subtotal,
                    OrderHId = newOrderH.OrderHId
                };

                newOrderH.Order_H_Order_D.Add(newOrderD);
            }
            newOrderH.TotalAmount = totalAmount;
            await repository.AddAsync(newOrderH);
            await repository.SaveChangesAsync();

            //Preparing The Payload
            ReqByOrderDataObj reqOrderData = new ReqByOrderDataObj()
            {
                OrderHId = newOrderH.OrderHId,
                CustFullName = cust.CustFullName
            };

            //Send to RabbitMQ
            await iIntegrationService.SendToRabbitMqDirectForTrxLogging(
              CommonConstant.INTEGRATION_MAPPING_CODE_ADD_SHIPPING,
              iConfiguration[CommonConstant.SEND_CUST_DATA_EXCHANGE_NAME], iConfiguration[CommonConstant.SEND_ORDER_DATA_ROUTE_KEY],
              new IntegrationRabbitMqHandlerObj()
              {
                  Payload = JsonConvert.SerializeObject(reqOrderData, Formatting.None,
                      new JsonSerializerSettings()
                      {
                          ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                      }),
                  IntegrationMapCode = CommonConstant.INTEGRATION_MAPPING_CODE_ADD_SHIPPING,
                  SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                  TrxNo = Guid.NewGuid().ToString()
              });
        }

        public async Task<ModelJournalObj> DummyCreateJournalDisb()
        {
            string trxNo = $"TRX_{new Random().Next(100, 1000)}";

            //Entity Setting
            var JrDisbObj = new
            {
                OfficeFrom = "HO",
                OfficeTo = "HO",
                Destination = "Supplier ABC",
                TrxNo = trxNo,
                TrxAmt = 3800000.00m,
                CurrCode = "IDR",
                OfficeBankAccCode = "BBCA - HO - BANK",

                PayD = new[]
                {
                    new
                    {
                        Descr = "Pembayaran Product 1",
                        ProductCode = "PROD001",
                        ApCode = "AP_CODE_1",
                        ApNo = $"AP_{new Random().Next(100,1000)}",


                        OutAmt = 1900000.00m
                    },
                    new
                    {
                        Descr = "Pembayaran Item 2",
                        ProductCode = "PROD002",
                        ApCode = "AP_CODE_1",
                        ApNo = $"AP_{new Random().Next(100,1000)}",


                        OutAmt = 1900000.00m
                    }
                }
            };

            Dictionary<string, object> objs = new()
            {
                { "JRDISBOBJ", JrDisbObj }
            };

            ModelJournalObj obj = new()
            {
                trxEventCode = "DSP_RAG",
                jrNo = "",
                currCode = "IDR",
                moduleCode = "FMS",
                trxCode = "DSP_RAG",
                trxNo = trxNo,
                trxDate = DateTime.Now,
                officeCode = "HO",
                currencyRates = new Dictionary<string, decimal>() { { "IDR", 1 } },
                reqUsername = "TRAINING",
                dataObjects = objs,
                agrmntNo = "AGR123"
            };
            ModelJournalObj modelJournalObj = await jrService.CreateJournalObj(obj, DateTime.Now);

            return modelJournalObj;
        }

        public async Task<ModelJournalObj> GenerateJournalDSPDummy()
        {
            string trxNo = $"TRX_RAG_{new Random().Next(100, 1000)}";

            //Entity Setting
            var JrDisbObj = new
            {
                OfficeFrom = "HO",
                OfficeTo = "HO",
                Destination = "Supplier ABC",
                TrxNo = trxNo,
                TrxAmt = 11550000.00m,
                CurrCode = "IDR",
                OfficeBankAccCode = "BBCA - HO - BANK",

                //Journal Media Group Setting
                PayD = new[]
                {
                    //Journal Media Group Fact Setting
                    new JrMItemValueGroupObj
                    {
                        Descr = "Pembayaran Product 1",
                        ProductCode = "PROD001",
                        ApCode = "AP_CODE_1",
                        ApNo = $"AP_{new Random().Next(100,1000)}",
                        OutAmt = 1900000.00m
                    },
                    new JrMItemValueGroupObj
                    {
                        Descr = "Pembayaran Item 2",
                        ProductCode = "PROD002",
                        ApCode = "AP_CODE_1",
                        ApNo = $"AP_{new Random().Next(100,1000)}",
                        OutAmt = 1900000.00m
                    },
                    new JrMItemValueGroupObj
                    {
                        Descr = "Pembayaran Product 3",
                        ProductCode = "PROD003",
                        ApCode = "AP_CODE_2",
                        ApNo = $"AP_{new Random().Next(100,1000)}",
                        OutAmt = 2750000.00m
                    },
                    new JrMItemValueGroupObj
                    {
                        Descr = "Pembayaran Item 4",
                        ProductCode = "PROD004",
                        ApCode = "AP_CODE_2",
                        ApNo = $"AP_{new Random().Next(100,1000)}",
                        OutAmt = 5000000.00m
                    }
                }
            };

            Dictionary<string, object> objs = new()
            {
                { "JRDISBOBJ", JrDisbObj }
            };

            ModelJournalObj obj = new()
            {
                trxEventCode = "DSP_RAG",
                jrNo = "",
                currCode = "IDR",
                moduleCode = "FMS",
                trxCode = "DSP_RAG",
                trxNo = trxNo,
                trxDate = DateTime.Now,
                officeCode = "HO",
                currencyRates = new Dictionary<string, decimal>() { { "IDR", 1 } },
                reqUsername = "TRAINING",
                dataObjects = objs,
                agrmntNo = "AGR123"
            };
            ModelJournalObj modelJournalObj = await jrService.CreateJournalObj(obj, DateTime.Now);

            return modelJournalObj;
        }


    }
}
