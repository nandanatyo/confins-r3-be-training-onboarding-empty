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
        private readonly ICustTrObService iCustTrObService;
        private readonly IOrderDTrObService iOrderDTrObService;
        private readonly IOrderHTrObService iOrderHTrObService;
        private readonly IProductTrObService iProductTrObService;
        private readonly ICustTrService iCustTrService;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;
        private readonly JournalTrService jrService;
        public OrderDTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, ICustTrObService iCustTrObService, IOrderDTrObService iOrderDTrObService, IProductTrObService iProductTrObService,  IOrderHTrObService iOrderHTrObService, ICustTrService iCustTrService, IIntegrationService iIntegrationService, IConfiguration iConfiguration, JournalTrService jrService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCustTrObService = iCustTrObService;
            this.iProductTrObService = iProductTrObService;
            this.iOrderDTrObService = iOrderDTrObService;
            this.iOrderHTrObService = iOrderHTrObService;
            this.iCustTrService = iCustTrService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
            this.jrService = jrService;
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
