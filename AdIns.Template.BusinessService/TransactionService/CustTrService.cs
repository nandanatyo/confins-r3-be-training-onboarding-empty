using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.DTO.Request.CUSTOMER.CustAddr;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.cust;
using AdIns.Template.DTO.Request.CustAddr;
using AdIns.Template.DTO.Request.general;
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

        public CustTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            ICustTrObService iCustTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCustTrObService = iCustTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Cust> AddCustAndCustAddr(ReqAddCustAndListCustAddrObj req)
        {
            //validasi customer by name
            ReqByNameObj reqByName = new ReqByNameObj()
            {
                name = req.CustFullName
            };

            //load existing cust
            Cust existingCust = iCustTrObService.GetCustByFullName(reqByName).Result;

            if (existingCust != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
            }

            //validasi ListCustAddress
            if (req.ListCustAddrs == null ||
                req.ListCustAddrs.ListCustAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    new[] { "ListCustAddrs or ListCustAddr is null" });
            }

            //pembuatan model baru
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
            //objeck untuk tampung list dari request
            List<ReqCustAddrObj> listReq = req.ListCustAddrs.ListCustAddr;

            foreach (ReqCustAddrObj custAddrbj in listReq)
            {
                CustAddr newCustAddr = new CustAddr()
                {
                    RefAddrId = custAddrbj.RefAddrId,
                    Address = custAddrbj.Address,
                };
                //tambahkan new cust addr ke entity new cust
                //Add Range
                newCust.Cust_Addrs.Add(newCustAddr);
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
    }
}
