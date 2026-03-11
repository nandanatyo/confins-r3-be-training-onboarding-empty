using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DTO.Request.CustAddr;
using AdIns.Service.QueryService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response.Cust;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class CustTrService : BaseService, ICustTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly ICustTrObService iCustTrObService;

        public CustTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository, 
            ICustTrObService iCustTrObService, IHttpContextAccessor ContextAncessor) 
            : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCustTrObService = iCustTrObService;
        }


        [Decorate(typeof(TransactionHandler))]
        public async Task<Cust> AddEditCustAndCustAddr(ReqAddEditCustAndListCustAddrObj req)
        {
            if(req.ListCustAddrs == null || req.ListCustAddrs.ListCustAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                {
                    "ListCustAddrs or ListCustAddr is null"
                });
            }
            Cust cust = new Cust();
            if(req.CustId > 0)
            {
                cust = await iCustTrObService.GetCustByCustId(new ReqByIdObj
                {
                    Id = req.CustId,
                });
                if (cust == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Customer not found" });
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
                List<CustAddr> custAddrs = await iCustTrObService.GetCustAddrsByCustId(new ReqByIdObj
                {
                    Id = req.CustId,
                });
                Console.WriteLine(custAddrs.Count);
                List<object> oldAddrs = custAddrs.Cast<object>().ToList();
                repository.RemoveRange(oldAddrs);
                foreach(ReqCustAddrObj addr in req.ListCustAddrs.ListCustAddr)
                {
                    CustAddr newCustAddr = new()
                    {
                        RefAddrId = addr.RefAddrId,
                        Address = addr.Address,
                    };
                    cust.CustAddrs.Add(newCustAddr);
                }
            }
            else
            {
                ReqByNameObj reqName = new()
                {
                    Name = req.CustFullName
                };
                Cust existingCust = await iCustTrObService.GetCustByFullName(reqName);
                if (existingCust != null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
                }
                cust = new()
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
                List<ReqCustAddrObj> listReq = req.ListCustAddrs.ListCustAddr;
                foreach (ReqCustAddrObj addr in listReq)
                {
                    CustAddr newCustAddr = new()
                    {
                        RefAddrId = addr.RefAddrId,
                        Address = addr.Address,
                    };
                    // add range
                    cust.CustAddrs.Add(newCustAddr);
                }
                await repository.AddAsync(cust);
            }
            try
            {
                await repository.SaveChangesAsync();
                return cust;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }
    }
}
