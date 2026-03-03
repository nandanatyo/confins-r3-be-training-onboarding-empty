using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.CustAddr;
using AdIns.Foundation.DTO.Request.UserOrganization.OfficeZipcodeMember;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class CustTrService : BaseService, ICustTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly ICustTrObService iCustTrObService;

        public CustTrService(TemplateContext context, IHttpContextAccessor iHttpContextAssesor, Func<BaseDbContext, IRepository> repository, ICustTrObService iCustTrObService) : base(iHttpContextAssesor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCustTrObService = iCustTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Cust> AddCustAndCustAddr(ReqAddCustAndCustAddrObj req)
        {
            //validasi customer by name
            ReqByNameObj reqByName = new ReqByNameObj()
            {
                name = req.CustFullName
            };

            //load existing Cust
            Cust existingCust = iCustTrObService.GetCustByCustFullName(reqByName).Result;

            if (existingCust != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
            }

            //VALIDASI LIST CUST ADDRESS
            if (req.ListCustAddrs == null || req.ListCustAddrs.ListCustAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    new[] { "ListCustAddrs or ListCustAddr is null" });
            }

            //buat model baru
            Cust newCust = new Cust()
            {
                CustFullName = req.CustFullName,
                Dob = req.Dob,
                BankName = req.BankName,
                BankBranch = req.BankBranch,
                BankAccountNo = req.BankAccountNo,
                Idno = req.IdNo,
                Gender = req.Gender,
                IsMarried = req.IsMarried,
                RefIdentityTypeId = req.RefIdentityTypeId
            };

            //object untuk tampung list dari request
            List<ReqCustAddrObj> listReq = req.ListCustAddrs.ListCustAddr;

            foreach (ReqCustAddrObj custAddrObj in listReq)
            {
                CustAddr newCustAddr = new CustAddr()
                {
                    RefAddrId = custAddrObj.RefAddrId,
                    Address = custAddrObj.Address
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
                throw new AdInsCustomException(ex.InnerException.Message ?? ex.Message);
            }
        }
    }
}
