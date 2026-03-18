using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.CustAddr;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Wishlist;
using AdIns.Template.DTO.Response.Wishlist;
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
        private readonly ICustTrObService icustTrObService;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;

        public CustTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, ICustTrObService custTrObService, IIntegrationService iIntegrationService, IConfiguration iConfiguration) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.icustTrObService = custTrObService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Cust> AddEditCustAndCustAddr(ReqAddCustAndListCustAddrObj req)
        {
            if (req.ListCustAddr == null || req.ListCustAddr.ListCustAddrs == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            var refIdentityTypeExists = context.RefIdentityType.Any(x => x.RefIdentityTypeId == req.RefIdentityTypeId);
            if (!refIdentityTypeExists)
            {
                throw new AdInsCustomException("Reference Identity Type tidak ditemukan");
            }

            ReqByNameObj reqByName = new ReqByNameObj
            {
                Name = req.CustFullName
            };

            Cust existingCust = await icustTrObService.GetCustByCustName(reqByName);

            try
            {
                List<ReqCustAddrObj> listReqCustAddr = req.ListCustAddr.ListCustAddrs;

                if (existingCust != null)
                {
                    existingCust.Dob = req.Dob;
                    existingCust.BankName = req.BankName;
                    existingCust.BankBranch = req.BankBranch;
                    existingCust.BankAccountNo = req.BankAccountNo;
                    existingCust.Gender = req.Gender;
                    existingCust.IsMarried = req.IsMarried;
                    existingCust.IdNo = req.IdNo;
                    existingCust.ReffIdentityTypeId = req.RefIdentityTypeId;

                    if (existingCust.CustAddrs != null && existingCust.CustAddrs.Any())
                    {
                        context.RemoveRange(existingCust.CustAddrs);
                    }

                    existingCust.CustAddrs = new List<CustAddr>();

                    foreach (ReqCustAddrObj custAddrObj in listReqCustAddr)
                    {
                        existingCust.CustAddrs.Add(new CustAddr()
                        {
                            ReffAddrId = custAddrObj.RefAddrId,
                            Address = custAddrObj.Address,
                        });
                    }

                    await repository.SaveChangesAsync();
                    return existingCust;
                }
                else
                {
                    Cust newCust = new Cust
                    {
                        CustFullName = req.CustFullName,
                        Dob = req.Dob,
                        BankName = req.BankName,
                        BankBranch = req.BankBranch,
                        BankAccountNo = req.BankAccountNo,
                        Gender = req.Gender,
                        IsMarried = req.IsMarried,
                        IdNo = req.IdNo,
                        ReffIdentityTypeId = req.RefIdentityTypeId,
                        CustAddrs = new List<CustAddr>()
                    };

                    foreach (ReqCustAddrObj custAddrObj in listReqCustAddr)
                    {
                        newCust.CustAddrs.Add(new CustAddr()
                        {
                            ReffAddrId = custAddrObj.RefAddrId,
                            Address = custAddrObj.Address,
                        });
                    }

                    await repository.AddAsync(newCust);
                    await repository.SaveChangesAsync();
                    return newCust;
                }
            }
            catch (Exception ex)
            {
                throw new AdInsCustomException(ex.Message);
            }
        }
        [Decorate(typeof(TransactionHandler))]
        public async Task AddCustAndWishlistFanout(ReqAddCustAndWishlistObj request)
        {
            ReqByIdNoObj reqByIdNo = new ReqByIdNoObj
            {
                IdNo = request.IdNo
            };

            Cust existingCust = await icustTrObService.GetCustByCustIdNo(reqByIdNo);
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
                ReffIdentityTypeId = request.RefIdentityTypeId,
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
                RefIdentityTypeId = newCust.ReffIdentityTypeId,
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
                  TrxNo = Guid.NewGuid().ToString(),
              });
        }
    }
}
