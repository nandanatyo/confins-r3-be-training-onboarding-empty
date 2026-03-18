using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.cust;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.cust_addr;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.CustomObj;
using AdIns.Template.DTO.Response.cust;
using AdIns.Template.Interface;
using AdIns.Template.DTO.RabbitMQ;
using Newtonsoft.Json;
using Microsoft.Extensions.Configuration;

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
            IIntegrationService iIntegrationService,
            IConfiguration iConfiguration,
            ICustTrObService iCustTrObService)
            : base(iHttpContextAccessor)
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
            //validasi customer
            ReqByNameObj reqByName = new ReqByNameObj()
            {
                name = req.CustFullName
            };

            //load existing cust
            Cust existingCust = iCustTrObService.GetCustByFullName(reqByName).Result;

            if (existingCust != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_CODE);
            }

            if(req.ListCustAddrs == null || req.ListCustAddrs.ListCustAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, 
                    new[] { "ListCustAddrs or ListCustAddr is null"});
            }

            Cust newCust = new Cust()
            {
                CustName = req.CustFullName,
                Dob = req.Dob,
                BankName = req.BankName,
                BankBranch = req.BankBranch,
                BankAccountNo = req.BankAccountNo,
                IdNo = req.IdNo,
                Gender = req.Gender,
                IsMarried = req.IsMarried,
                RefIdentityTypeId = req.RefIdentityTypeId
            };
            List<ReqCustAddrObj> listReq = req.ListCustAddrs.ListCustAddr;

            foreach (ReqCustAddrObj custAddrbj in listReq)
            {
                CustAddr newCustAddr = new CustAddr()
                {
                    RefAddrId = custAddrbj.RefAddrId,
                    Address = custAddrbj.Address,
                };

                newCust.CustAddresses.Add(newCustAddr);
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
                return newCust;
            }
        }
        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditCustAndCustAddr(ReqAddEditCustAndListCustAddrObj req)
        {
            Cust cust;

            if (req.CustId > 0)
            {
                cust = context.Cust.Where(x => x.CustId == req.CustId).FirstOrDefault();
                if (cust == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Customer Id " + req.CustId });
                }

                var existingAddresses = context.CustAddr.Where(x => x.CustId == req.CustId).ToList();
                if (existingAddresses.Any())
                {
                    context.CustAddr.RemoveRange(existingAddresses);
                }
            }
            else
            {
                cust = new Cust();
                await repository.AddAsync(cust);
            }

            cust.CustName = req.CustFullName;
            cust.Dob = req.Dob;
            cust.BankName = req.BankName;
            cust.BankBranch = req.BankBranch;
            cust.BankAccountNo = req.BankAccountNo;
            cust.IdNo = req.IdNo;
            cust.Gender = req.Gender;
            cust.IsMarried = req.IsMarried;
            cust.RefIdentityTypeId = req.RefIdentityTypeId;

            if (req.ListCustAddrs != null && req.ListCustAddrs.ListCustAddr != null)
            {
                foreach (var item in req.ListCustAddrs.ListCustAddr)
                {
                    CustAddr newAddr = new CustAddr
                    {
                        RefAddrId = item.RefAddrId,
                        Address = item.Address,
                        CustId = cust.CustId
                    };
                    cust.CustAddresses.Add(newAddr);
                }
            }

            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddCustAndWishlistFanout(ReqAddCustAndWishlistObj request)
        {
            ReqByIdNoObj reqByIdNo = new ReqByIdNoObj
            {
                IdNo = request.IdNo
            };

            Cust existingCust = await iCustTrObService.GetCustByCustIdNo(reqByIdNo);
            if (existingCust != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_CODE);
            }

            Cust newCust = new Cust
            {
                CustName = request.CustFullName,
                Dob = request.Dob,
                BankName = request.BankName,
                BankBranch = request.BankBranch,
                BankAccountNo = request.BankAccountNo,
                IdNo = request.IdNo,
                Gender = request.Gender,
                IsMarried = request.IsMarried,
                RefIdentityTypeId = request.RefIdentityTypeId,
                Cust_Wishlists = new List<Wishlist>()
            };

            foreach (WishlistObj wishlistObj in request.ListWishlist)
            {
                Wishlist newWishlist = new Wishlist
                {
                    CustId = newCust.CustId,
                    ProductId = wishlistObj.ProductId
                };
                newCust.Cust_Wishlists.Add(newWishlist);
            }


            //Code Here Integration
            ResAddCustAndWishlistObj custdata = new ResAddCustAndWishlistObj
            {
                CustId = newCust.CustId,
                CustFullName = newCust.CustName,
                Dob = newCust.Dob,
                BankName = newCust.BankName,
                BankBranch = newCust.BankBranch,
                BankAccountNo = newCust.BankAccountNo,
                IdNo = newCust.IdNo,
                Gender = newCust.Gender,
                IsMarried = newCust.IsMarried,
                RefIdentityTypeId = newCust.RefIdentityTypeId,
                ListWishlist = newCust.Cust_Wishlists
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
                  IntegrationMapCode = "SEND_CUST_DATA_NATHAN",
                  SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                  TrxNo = Guid.NewGuid().ToString()
              });
        }
    }
}
