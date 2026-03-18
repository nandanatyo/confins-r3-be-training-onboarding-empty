using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
using AdIns.Template.DTO.Request.customer;
using AdIns.Template.DTO.Request.CustomObj;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using VaultSharp.V1.SystemBackend.MFA.Duo;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class CustTrService : BaseService, ICustTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly ICustTrObService iCustTrObService;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration; // pake yang microsoft

        public CustTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            ICustTrObService iCustTrObService,
            IIntegrationService iIntegrationService,
            IConfiguration iConfiguration) : base(iHttpContextAccessor)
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
            // Validasi customer by name
            ReqByNameObj reqByName = new ReqByNameObj()
            {
                name = request.CustFullName
            };

            // load existing cust
            Cust existingCust = iCustTrObService.GetCustByFullName(reqByName)
                .Result;
            if (existingCust != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
            }

            // Validasi ListCustAddr
            if (request.ListCustAddrs == null || request.ListCustAddrs.ListCustAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    new[] { "ListCustAddrs or ListCustAddr is null" });
            }
            try
            {
                Cust resultCust;
                ReqByIdObj reqById = new ReqByIdObj()
                {
                    id = request.CustId
                };
                Cust custEdit = iCustTrObService.GetCustById(reqById).Result;
                if(custEdit == null)
                {
                    // Buat model baru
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
                    foreach (ReqCustAddrObj custAddrObj in listReq)
                    {
                        CustAddr newCustAddr = new CustAddr()
                        {
                            RefAddrId = custAddrObj.RefAddrId,
                            Address = custAddrObj.Address
                        };
                        // Tambahkan new custAddr ke entity new cust
                        // Add Range
                        newCust.CustAddrs.Add(newCustAddr);
                    }
                    await repository.AddAsync(newCust);
                    resultCust = newCust;
                }
                else
                {
                    custEdit.CustFullName = request.CustFullName;
                    custEdit.Dob = request.Dob;
                    custEdit.BankName = request.BankName;
                    custEdit.BankBranch = request.BankBranch;
                    custEdit.BankAccountNo = request.BankAccountNo;
                    custEdit.IdNo = request.IdNo;
                    custEdit.Gender = request.Gender;
                    custEdit.IsMarried = request.IsMarried;
                    custEdit.RefIdentityTypeId = request.RefIdentityTypeId;

                    List<ReqCustAddrObj> listReq = request.ListCustAddrs.ListCustAddr;

                    var existingAddresses = context.CustAddr.Where(x => 
                    x.CustId == request.CustId).ToList();

                    if (existingAddresses.Any())
                    {
                        context.CustAddr.RemoveRange(existingAddresses);
                    }

                    foreach (ReqCustAddrObj custAddrObj in listReq)
                    {
                        CustAddr newCustAddr = new CustAddr()
                        {
                            RefAddrId = custAddrObj.RefAddrId,
                            Address = custAddrObj.Address
                        };
                        // Tambahkan new custAddr ke entity new cust
                        // Add Range
                        custEdit.CustAddrs.Add(newCustAddr);
                    }

                    resultCust = custEdit;
                }
                await repository.SaveChangesAsync();
                return resultCust;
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
                Code = request.IdNo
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
