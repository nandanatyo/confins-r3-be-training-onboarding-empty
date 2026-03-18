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
using AdIns.Template.DTO.Response.Cust;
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
        private TemplateContext context;
        private IRepository repository;
        private readonly ICustTrObService iCustTrObService;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;

        public CustTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, ICustTrObService iCustTrObService, IIntegrationService iIntegrationService, IConfiguration iConfiguration) : base(iHttpContextAccessor)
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
            if (request.ListCustAddrs == null || request.ListCustAddrs.ListCustAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "ListCustAddrs or ListCustAddr is null" });
            }

            Cust existingCust = await iCustTrObService.GetCustById(new ReqByIdObj { id = request.CustId });
            List<ReqCustAddrObj> ListReq = request.ListCustAddrs.ListCustAddr;

            Cust cust;
            if (existingCust == null)
            {
                Cust existingCustIdNo = await iCustTrObService.GetCustByIdNo(new ReqByCodeObj { code = request.IdNo });
                if (existingCustIdNo != null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DUPL_CUSTIDNO);
                }

                Cust existingCustName = await iCustTrObService.GetCustByFullName(new ReqByNameObj { name = request.CustFullName });
                if (existingCustName != null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
                }

                cust = new Cust()
                {
                    CustFullName = request.CustFullName,
                    Dob = request.Dob,
                    BankName = request.BankName,
                    BankBranch = request.BankBranch,
                    BankAccountNo = request.BankAccountNo,
                    IdNo = request.IdNo,
                    Gender = request.Gender,
                    IsMarried = request.IsMarried,
                    RefIdentityTypeId = request.RefIdentityTypeId
                };


                foreach (ReqCustAddrObj req in ListReq)
                {
                    CustAddr newCustAddr = new CustAddr()
                    {
                        RefAddrId = req.RefAddrId,
                        Address = req.Address,
                    };
                    cust.CustAddrs.Add(newCustAddr);
                }
                await repository.AddAsync(cust);
            }
            else
            {
                cust = existingCust;
                cust.CustFullName = request.CustFullName;
                cust.Dob = request.Dob;
                cust.BankName = request.BankName;
                cust.BankBranch = request.BankBranch;
                cust.BankAccountNo = request.BankAccountNo;
                cust.Gender = request.Gender;
                cust.IsMarried = request.IsMarried;
                cust.RefIdentityTypeId = request.RefIdentityTypeId;

                var existingAddrs = context.CustAddr.Where(x => x.CustId == cust.CustId).ToList();

                //var requestIds = ListReq
                //    .Where(x => x.CustAddrId != 0)
                //    .Select(x => x.CustAddrId)
                //    .ToList();

                //var deletedAddrs = existingAddrs
                //    .Where(x => !requestIds.Contains(x.CustAddrId))
                //    .ToList();

                context.CustAddr.RemoveRange(existingAddrs);

                foreach (ReqCustAddrObj req in ListReq)
                {
                    CustAddr newCustAddr = new CustAddr()
                    {
                        CustId = cust.CustId,
                        RefAddrId = req.RefAddrId,
                        Address = req.Address,
                    };
                    cust.CustAddrs.Add(newCustAddr);
                }
            }

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

            return cust;
        }
        public async Task AddCustAndWishlistFanout(ReqAddCustAndWishlistObj request)
        {
            Cust existingCust = await iCustTrObService.GetCustByIdNo(new ReqByCodeObj { code = request.IdNo });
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

                  IntegrationMapCode = "SEND_CUST_DATA_TEST_FANOUT_DEVA",
                  SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                  TrxNo = Guid.NewGuid().ToString()
              });

        }

    }
}
