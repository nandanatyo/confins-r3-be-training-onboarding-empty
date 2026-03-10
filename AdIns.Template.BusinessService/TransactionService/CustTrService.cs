using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.CustAddr;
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

namespace AdIns.Template.BusinessService.TransactionService
{
    public class CustTrService : BaseService, ICustTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly ICustTrObService icustTrObService;

        public CustTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, ICustTrObService custTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.icustTrObService = custTrObService;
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
    }
}
