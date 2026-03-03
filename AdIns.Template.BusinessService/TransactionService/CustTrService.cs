using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.cust;
using AdIns.Template.DTO.Request.CustAddr;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Cust;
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
        private readonly ICustTrObService iCustTrObService;

        public CustTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository, 
            ICustTrObService iCustTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCustTrObService = iCustTrObService;
        }
        [Decorate(typeof(TransactionHandler))]
        public async Task<Cust> AddCustAndTaskAddr(ReqAddCustAndListCustAddrObj req)
        {
            ReqByNameObj reqByName = new ReqByNameObj()
            {
                name = req.CustFullName
            };

            Cust existingCust = iCustTrObService.GetCustByFullName(reqByName).Result;

            if (existingCust != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPLICATE_USERNAME);
            }

            if (req.ListCustAddrs == null || req.ListCustAddrs.ListCustAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] {"ListCustAddr or ListCustAddrs is null"});
            }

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
                RefIdentityTypeId = req.RefIdentityTypeId,
            };

            List<ReqCustAddrObj> listReq = req.ListCustAddrs.ListCustAddr;

            foreach (ReqCustAddrObj custAddrObj in listReq) {

                CustAddr newCustAddr = new CustAddr()
                {
                    RefAdrrId = custAddrObj.RefAddrId,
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
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

        }

        public async Task<ResCustDetailObj> GetCustomerById(ReqByIdObj req)
        {
            if (req.id <= 0)
                throw new Exception("Id tidak valid");

            var customer = await iCustTrObService.GetCustomerDetailById(req);

            if (customer == null)
                throw new Exception("Customer tidak ditemukan");

            return customer;
        }
    }
}
