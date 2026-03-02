using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.CustAddr;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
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

        public CustTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            ICustTrObService iCustTrObService
            ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCustTrObService = iCustTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddCustAndCustAddr(ReqAddCustAndListCustAddrObj request)
        {
            //  Start request validation
            ReqByNameObj reqByName = new ReqByNameObj() { Name = request.CustFullName };
            Cust cust = iCustTrObService.GetCustByFullName(reqByName).Result;
            if (cust != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
            }

            if (request.ListCustAddrs == null || request.ListCustAddrs.ListCustAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }
            //  End request validation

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
                RefIdendityTypeId = request.RefIdentityTypeId
            };

            List<ReqCustAddrObj> listReq = request.ListCustAddrs.ListCustAddr;

            foreach(ReqCustAddrObj custAddr in listReq)
            {
                CustAddr newCustAddr = new CustAddr()
                {
                    RefAddrId = custAddr.RefAddrId,
                    Address = custAddr.Address
                };
                newCust.Addresses.Add(newCustAddr);
            }

            try
            {
                await repository.AddAsync(newCust);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }
    }
}
