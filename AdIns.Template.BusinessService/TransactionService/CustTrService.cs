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
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Wishlist;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.CustWishlist;
using AdIns.Template.DTO.Response.Wishlist;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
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
        private readonly IConfiguration iConfiguration;

        public CustTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository,
            ICustTrObService iCustTrObService, IHttpContextAccessor iHttpContextAccessor,
            IIntegrationService iIntegrationService, IConfiguration iConfiguration
            ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCustTrObService = iCustTrObService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Cust> AddCustAndCustAddr(ReqAddCustAndListCustAddrObj request)
        {
            ReqByNameObj reqByName = new ReqByNameObj()
            {
                Name = request.CustFullName
            };

            Cust existingCust = iCustTrObService.GetCustByFullName(reqByName).Result;
            if(existingCust != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
            }

            if(request.ListCustAddrs == null || request.ListCustAddrs.ListCustAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                {
                    "ListCustAddrs or ListCustAddr is null"
                });
            }

            Cust newCust = new Cust()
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
            };

            List<ReqCustAddrObj> listReq = request.ListCustAddrs.ListCustAddr;

            // Add Range looping di sini
            foreach (ReqCustAddrObj custAddrObj in listReq)
            {
                CustAddr newCustAddr = new CustAddr()
                {
                    RefAddrId = custAddrObj.RefAddrId,
                    Address = custAddrObj.Address,
                };
                newCust.Addresses.Add(newCustAddr);
            }

            try
            {
                await repository.AddAsync(newCust);
                await repository.SaveChangesAsync();

                return newCust;
            } catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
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
                CustFullName = request.CustFullName,
                Dob = request.Dob,
                BankName = request.BankName,
                BankBranch = request.BankBranch,
                BankAccountNo = request.BankAccountNo,
                IdNo = request.IdNo,
                Gender = request.Gender,
                IsMarried = request.IsMarried,
                RefIdentityTypeId = request.RefIdentityTypeId,
                Custs_Wishlist = new List<Wishlist>()
            };

            foreach (WishlistObj wishlistObj in request.ListWishlist)
            {
                Wishlist newWishlist = new Wishlist
                {
                    CustId = newCust.CustId,
                    ProductId = wishlistObj.ProductId
                };
                newCust.Custs_Wishlist.Add(newWishlist);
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
                ListWishlist = newCust.Custs_Wishlist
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

        [Decorate(typeof(TransactionHandler))]
        public async Task<Cust> EditCustAndCustAddr(ReqEditCustAndListCustAddrObj request)
        {
            if (request.ListCustAddrs == null || request.ListCustAddrs.ListCustAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                {
                    "ListCustAddrs or ListCustAddr is null"
                });
            }

            var existingCust = await context.Cust
                .Where(x => x.CustId == request.CustId)
                .FirstOrDefaultAsync();

            if (existingCust == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            if (existingCust.CustFullName != request.CustFullName)
            {
                ReqByNameObj reqByName = new ReqByNameObj()
                {
                    Name = request.CustFullName
                };

                Cust duplicateCheckCust = await iCustTrObService.GetCustByFullName(reqByName);

                if (duplicateCheckCust != null && duplicateCheckCust.CustId != request.CustId)
                {
                    throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
                }
            }

            try
            {
                existingCust.CustFullName = request.CustFullName;
                existingCust.Dob = request.Dob;
                existingCust.BankName = request.BankName;
                existingCust.BankBranch = request.BankBranch;
                existingCust.BankAccountNo = request.BankAccountNo;
                existingCust.IdNo = request.IdNo;
                existingCust.Gender = request.Gender;
                existingCust.IsMarried = request.IsMarried;
                existingCust.RefIdentityTypeId = request.RefIdentityTypeId;

                var oldAddresses = await context.CustAddr
                    .Where(x => x.CustId == request.CustId)
                    .ToListAsync();

                context.CustAddr.RemoveRange(oldAddresses);

                List<ReqCustAddrObj> listReq = request.ListCustAddrs.ListCustAddr;
                foreach (ReqCustAddrObj custAddrObj in listReq)
                {
                    CustAddr newCustAddr = new CustAddr()
                    {
                        CustId = request.CustId,
                        RefAddrId = custAddrObj.RefAddrId,
                        Address = custAddrObj.Address,
                    };
                    context.CustAddr.Add(newCustAddr);
                }
                await repository.SaveChangesAsync();

                return existingCust;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to update customer! " + ex.InnerException?.Message);
            }
        }
    }
}
