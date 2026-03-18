using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.CustAddr;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Wishlist;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class CustTrService : BaseService, ICustTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly ICustTrObService iCustTrObService;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;

        public CustTrService(TemplateContext context, 
            IHttpContextAccessor iHttpContextAccessor, 
            Func<BaseDbContext, IRepository> repository,
            ICustTrObService iCustTrObService,
            IIntegrationService iIntegrationService,
            IConfiguration iConfiguration):base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCustTrObService = iCustTrObService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Cust> AddCustAndCustAddr(ReqAddCustAndListCustAddrObj req)
        {
            //Validasi by customer name
            ReqByNameObj reqByName = new ReqByNameObj()
            {
                name = req.CustFullName
            };

            //load existing cust
            Cust existingCust = iCustTrObService.GetCustByFullName(reqByName).Result;

            if (existingCust != null){
                throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
            }


            if(req.ListCustAddrs == null || req.ListCustAddrs.ListCustAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "ListCustAddrs or ListCustAddr is null" });
            }

            //pembuatan model baru
            Cust newCust = new Cust()
            {
                CustFullName = req.CustFullName,
                Dob = req.Dob,
                BankName=req.BankName,
                BankBranch=req.BankBranch,
                BankAccountNo=req.BankAccountNo,
                IdNo=req.IdNo,
                Gender=req.Gender,
                IsMarried=req.IsMarried,
                RefIdentityTypeId=req.RefIdentityTypeId
            };

            //object untuk tampung list dari request
            List<ReqCustAddrObj> listReq = req.ListCustAddrs.ListCustAddr;

            foreach (ReqCustAddrObj custAddrObj in listReq)
            {
                CustAddr newCustAddr = new CustAddr()
                {
                    RefAddrId = custAddrObj.RefAddrId,
                    Address = custAddrObj.Address
                };

                newCust.CustAddrs.Add(newCustAddr);
            }
            try
            {
                await repository.AddAsync(newCust);
                await repository.SaveChangesAsync();
                return newCust;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddCustAndWishlistFanout(ReqAddCustAndWishlistObj request)
        {
            ReqByCodeObj reqByIdNo = new ReqByCodeObj
            {
                code = request.IdNo
            };

            Cust existingCust = await iCustTrObService.GetCustByIdNo(reqByIdNo);
            if (existingCust != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_CODE);
            }

            Cust newCust = new Cust
            {
                CustFullName = request.CustFullName,
                Dob = request.Dob,
                BankName = request.BankName,
                BankBranch = request.BankBranch,
                BankAccountNo = request.BankAccountNo,
                IdNo = request.IdNo,
                Gender = request.Gender,
                IsMarried = request.IsMarried,
                RefIdentityTypeId = request.RefIdentityTypeId,
                Wishlists = new List<Wishlist>()
            };

            foreach (WishlistObj wishlistObj in request.ListWishlist)
            {
                Wishlist newWishlist = new Wishlist
                {
                    CustID = newCust.CustId,
                    ProductID = wishlistObj.ProductId
                };
                newCust.Wishlists.Add(newWishlist);
            }


            //Code Here Integration
            ResAddCustAndWishlistObj custdata = new ResAddCustAndWishlistObj
            {
                CustId = newCust.CustId,
                CustFullName = newCust.CustFullName,
                Dob = newCust.Dob,
                BankName = newCust.BankName,
                BankBranch = newCust.BankBranch,
                BankAccountNo = newCust.BankAccountNo,
                IdNo = newCust.IdNo,
                Gender = newCust.Gender,
                IsMarried = newCust.IsMarried,
                RefIdentityTypeId = newCust.RefIdentityTypeId,
                ListWishlist = newCust.Wishlists
                               .Select(x => new WishListObj
                               {
                                   CustId = x.CustID,
                                   ProductId = x.ProductID
                               }).ToList()
            };

            await iIntegrationService.SendToRabbitMqFanoutForTrxLogging(
              iConfiguration[CommonConstant.SEND_CUST_DATA_ROUTE_KEY], "ex.sendcustdata.fanout",
              new IntegrationRabbitMqHandlerObj()
              {
                  Payload = JsonConvert.SerializeObject(custdata, Formatting.None,
                      new JsonSerializerSettings()
                      {
                          ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                      }),
                  IntegrationMapCode = "SEND_CUST_DATA_TEST_JOCELYN",
                  SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                  TrxNo = Guid.NewGuid().ToString()
              });
        }
    }
}
