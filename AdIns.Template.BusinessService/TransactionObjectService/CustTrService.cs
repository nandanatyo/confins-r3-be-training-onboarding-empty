using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.CustAddr;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Antlr.Runtime.Misc;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class CustTrService : BaseService, ICustTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly ICustTrobService custTrobService;
        private ReqByNameObj reqByName;

        public CustTrService(TemplateContext context,
            IHttpContextAccessor httpContextAccessor,
            System.Func<BaseDbContext, IRepository> repository,
            ICustTrobService custTrobService) : base(httpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.custTrobService = custTrobService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Cust> AddCustAndCustAddr(ReqAddCustandListCustAddrObj req)
        {
            //validasi cust
            ReqByNameObj reqByNameObj = new ReqByNameObj()
            {
                Name = req.CustFullName
            };

            //load existing cust
            Cust existingCust = custTrobService.GetCustByFullName(reqByNameObj).Result;

            if (existingCust != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPLICATE_NAME);
            }

            //validasi ListCustAddres
            if (req.ListCustAddrs == null ||
                req.ListCustAddrs == null)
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
                Ref_Identity_Type_Id = req.RefIdentityTypeId
            };
            //OBJEK UTK TMBH LIST DR REQ
            List<ReqCustAddObj> listreq = req.ListCustAddrs.ListCustAddrObj;

            foreach (ReqCustAddObj custAddrObj in listreq)
            {
                CustAddr custAddr = new CustAddr()
                {
                    Ref_Addr_Id = custAddrObj.RefAddrId,
                    Address = custAddrObj.Address,
                };
                newCust.CustAddrs.Add(custAddr);
            }
            try
            {
                await repository.AddAsync(newCust);
                await repository.SaveChangesAsync();
                return newCust;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}
