using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.cust;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.custaddr;
using AdIns.Template.DTO.Request.CustomObj;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.cust;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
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
        private readonly IRabbitManagerService iRabbitManagerService;
        private readonly IConfiguration iConfiguration;


        public CustTrService(TemplateContext context, 
            IHttpContextAccessor iHttpContextAccessor, 
            Func<BaseDbContext, IRepository> repository,
            ICustTrObService iCustTrObService, IIntegrationService iIntegrationService, IRabbitManagerService iRabbitManagerService, IConfiguration iConfiguration) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCustTrObService = iCustTrObService;
            this.iIntegrationService = iIntegrationService;
            this.iRabbitManagerService = iRabbitManagerService;
            this.iConfiguration = iConfiguration;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Cust> AddCustAndCustAddr (ReqAddCustAndListCustAddrObj req)
        {
            if (req.ListCustAddrs == null || req.ListCustAddrs.ListCustAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "ListCustAddrs or ListCustAddr is null" });
            }

            Cust cust;

            if (req.CustId != null && req.CustId > 0)
            {
                cust = await context.Cust
                    .Where(x => x.CustId == req.CustId)
                    .FirstOrDefaultAsync();

                if (cust == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
                }

                cust.CustFullName = req.CustFullName;
                cust.Dob = req.Dob;
                cust.BankName = req.BankName;
                cust.BankBranch = req.BankBranch;
                cust.BankAccountNo = req.BankAccountNo;
                cust.IdNo = req.IdNo;
                cust.Gender = req.Gender;
                cust.IsMarried = req.IsMarried;
                cust.RefIdentityTypeId = req.RefIdentityTypeId;

                var oldAddrs = context.CustAddr
                    .Where(x => x.CustId == cust.CustId)
                    .ToList();

                context.CustAddr.RemoveRange(oldAddrs);
            }
            else
            {
                ReqByNameObj reqByName = new ReqByNameObj
                {
                    Name = req.CustFullName
                };

                Cust existingCust = await iCustTrObService.GetCustByFullName(reqByName);

                if (existingCust != null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
                }

                cust = new Cust()
                {
                    CustFullName = req.CustFullName,
                    Dob = req.Dob,
                    BankName = req.BankName,
                    BankBranch = req.BankBranch,
                    BankAccountNo = req.BankAccountNo,
                    IdNo = req.IdNo,
                    Gender = req.Gender,
                    IsMarried = req.IsMarried,
                    RefIdentityTypeId = req.RefIdentityTypeId
                };

                await repository.AddAsync(cust);
                await repository.SaveChangesAsync(); // penting supaya CustId ada
            }

            foreach (var custAddrObj in req.ListCustAddrs.ListCustAddr)
            {
                CustAddr newCustAddr = new CustAddr()
                {
                    CustId = cust.CustId,
                    RefAddrId = custAddrObj.RefAddrId,
                    Address = custAddrObj.Address
                };

                await repository.AddAsync(newCustAddr);
            }

            await repository.SaveChangesAsync();

            return cust;
        }



        [Decorate(typeof(TransactionHandler))]
        public async Task AddCustAndWishlistFanout(ReqAddCustAndWishlistObj request)
        {
            ReqByCodeObj reqByIdNo = new ReqByCodeObj
            {
                Code = request.IdNo
            };

            Cust existingCust = await iCustTrObService.GetCustByCustIdNo(reqByIdNo);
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
                    CustId = newCust.CustId,
                    ProductId = wishlistObj.ProductId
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
                                   CustId = x.CustId,
                                   ProductId = x.ProductId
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
                  IntegrationMapCode = CommonConstant.INTEGRATION_MAPPING_CODE_SEND_CUST_DATA,
                  SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                  TrxNo = Guid.NewGuid().ToString()
              });
        }
    }
}
