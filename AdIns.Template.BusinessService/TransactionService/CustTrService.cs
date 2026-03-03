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
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class CustTrService : BaseService, ICustTrService
    {
        private readonly TemplateContext context;
        private readonly ICustTrObService iCustTrObService;
        private readonly IRepository repository;

        public CustTrService(
            TemplateContext context,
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
        public async Task<Cust> AddCustAndCustAddr(ReqAddCustAndListCustAddrObj req)
        {
            //validate request object
            //validate business rules
            ReqByNameObj reqByName = new ReqByNameObj
            {
                Name = req.CustFullName
            };

            //load existing data if needed
            Cust existingCust = iCustTrObService.GetCustByFullName(reqByName).Result;

            if (existingCust != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
            }

            if (req.ListCustAddr == null || req.ListCustAddr.ListCustAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "ListCustAddrs or ListCustAddr is null" });
            }

            Cust newCust = new Cust()
            {
                //TODO: Add attribute for cust
                CustFullName = req.CustFullName,
                Dob = req.Dob,
                BankName = req.BankName,
                BankBranch = req.BankBranch,
                BankAccountNo = req.BankAccountNo,
                IdNo = req.IdNo,
                Gender = req.Gender,
                IsMarried = req.IsMarried,
                RefIdentityTypeId = req.RefIdentityTypeId,
            };

            //object manipulation
            List<ReqCustAddrObj> listReq = req.ListCustAddr.ListCustAddr;

            foreach (ReqCustAddrObj custAddrObj in listReq)
            {
                CustAddr newCustAddr = new CustAddr()
                {
                    ReffAddrId = custAddrObj.RefAddrId,
                    Address = custAddrObj.Addres,
                };
                //add new custAddr to newCust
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
                //log error
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

        }
    }
}
