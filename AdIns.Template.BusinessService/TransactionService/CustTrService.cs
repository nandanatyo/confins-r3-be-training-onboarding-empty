using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.CustAddr;
using AdIns.Template.DTO.Request.customer;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.customer;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaultSharp.V1.SystemBackend.MFA.Duo;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class CustTrService : BaseService, ICustTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly ICustTrObService iCustTrObService;

        public CustTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
        Func<BaseDbContext, IRepository> repository, ICustTrObService iCustTrObService)
        : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCustTrObService = iCustTrObService;
        }
        [Decorate(typeof(TransactionHandler))]
        public async Task<Cust> AddCustAndCustAddr(ReqAddCustAndListCustAddrObj req)
        {
            // Validasi req object (yang datang dari frontend)

            // Validasi Customer by name
            ReqByNameObj reqByName = new ReqByNameObj()
            {
                name = req.CustFullName
            };

            // Load Existing Cust
            Cust existingCust = await iCustTrObService.GetCustByFullName(reqByName);

            // Get cust by Id
            ReqByIdObj reqById = new ReqByIdObj()
            {
                id = req.CustId
            };
            Cust CustById = await iCustTrObService.GetCustByCustId(reqById);

            if (existingCust != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
            }
            // Validasi listCustAddr (cek apakah list yang datang dari front end itu benar atau tidak?)
            if (req.ListCustAddrs == null || req.ListCustAddrs.ListCustAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] {"List Custaddrs or ListCustAddr is null"});
            }
            Cust resultCust;
            if(CustById != null)
            {
                CustById.CustFullName = req.CustFullName;
                CustById.CustFullName = req.CustFullName;
                CustById.Dob = req.Dob;
                CustById.BankName = req.BankName;
                CustById.BankBranch = req.BankBranch;
                CustById.BankAccountNo = req.BankAccountNo;
                CustById.IdNo = req.IdNo;
                CustById.Gender = req.Gender;
                CustById.IsMarried = req.IsMarried;
                CustById.RefIdentityTypeId = req.RefIdentityTypeId;

                var existingAddress = context.Cust_Addr.Where(x => x.CustId == req.CustId).ToList();
                if (existingAddress.Any())
                {
                    context.Cust_Addr.RemoveRange(existingAddress);
                }

                List<ReqCustAddrObj> ListReq = req.ListCustAddrs.ListCustAddr;
                foreach (ReqCustAddrObj custAddrObj in ListReq)
                {
                    Cust_Addr newCustAddr = new Cust_Addr()
                    {
                        RefAddrId = custAddrObj.RefAddrId,
                        Address = custAddrObj.Address
                    };
                    // Tambahkan newCustAddr ke entity newCust
                    CustById.CustAddrs.Add(newCustAddr);
                }
                resultCust = CustById;
            } else
            {
                // Pembuatan model baru
                Cust newCust = new Cust()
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

                // Obj untuk tampung list dari req
                List<ReqCustAddrObj> ListReq = req.ListCustAddrs.ListCustAddr;
                foreach (ReqCustAddrObj custAddrObj in ListReq)
                {
                    Cust_Addr newCustAddr = new Cust_Addr()
                    {
                        RefAddrId = custAddrObj.RefAddrId,
                        Address = custAddrObj.Address
                    };
                    // Tambahkan newCustAddr ke entity newCust
                    newCust.CustAddrs.Add(newCustAddr);
                }
                await repository.AddAsync(newCust);
                resultCust = newCust;
            }
            
            try
            {
                await repository.SaveChangesAsync();
                return resultCust;
            } catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }
    }
}
