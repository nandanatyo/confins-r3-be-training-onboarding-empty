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
        public async Task<Cust> AddCustAndCustAddr(ReqAddCustAndListCustAddrObj req)
        {

            ReqByNameObj reqByName = new ReqByNameObj
            {
                Name = req.CustFullName
            };

            Cust existingCust = icustTrObService.GetCustByCustName(reqByName).Result;
            if (existingCust != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
            }

            if (req.ListCustAddr == null || req.ListCustAddr.ListCustAddrs == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            var refIdentityTypeExists = context.RefIdentityType.Any(x => x.RefIdentityTypeId == req.RefIdentityTypeId);
            if (!refIdentityTypeExists)
            {
                throw new AdInsCustomException("Reference Identity Type tidak ditemukan");
            }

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
            };

            List<ReqCustAddrObj> listCustAddr = req.ListCustAddr.ListCustAddrs;

            foreach (ReqCustAddrObj custAddrObj in listCustAddr)
            {
                CustAddr newCustAddr = new CustAddr()
                {
                    ReffAddrId = custAddrObj.RefAddrId,
                    Address = custAddrObj.Address,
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
                throw new AdInsCustomException(ex.Message);

            }
        }
    }
}
