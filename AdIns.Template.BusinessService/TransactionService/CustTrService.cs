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

        public async Task<Cust> AddEditCustAndCustAddr(ReqAddCustAndCustAddrObj req)
        {
            Cust cust;

            //validasi customer by name
            ReqByNameObj reqByName = new ReqByNameObj()
            {
                name = req.CustFullName
            };

            if (req.CustId == 0)
            {

                Cust existingCust = await iCustTrObService.GetCustByCustFullName(reqByName);

                if (existingCust != null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
                }

                if (req.ListCustAddrs == null || req.ListCustAddrs.ListCustAddr == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                        new[] { "ListCustAddrs or ListCustAddr is null" });
                }

                cust = new Cust()
                {
                    CustFullName = req.CustFullName,
                    Dob = req.Dob,
                    BankName = req.BankName,
                    BankBranch = req.BankBranch,
                    BankAccountNo = req.BankAccountNo,
                    Idno = req.IdNo,
                    Gender = req.Gender.ToUpper(),
                    IsMarried = req.IsMarried,
                    RefIdentityTypeId = req.RefIdentityTypeId
                };

                await repository.AddAsync(cust);
            }
            else
            {

                ReqByIdObj reqById = new ReqByIdObj()
                {
                    Id = req.CustId
                };

                cust = await iCustTrObService.GetCustByCustId(reqById);
                Cust existingIdNo = context.Cust
                                    .Where(x => x.Idno == req.IdNo)
                                    .FirstOrDefault();
                //check if idno exist
                if (existingIdNo != null && req.IdNo != cust.Idno)
                {
                    throw new AdInsCustomException(ExceptionConstant.DUPL_CODE);
                }

                if (cust == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
                }

                cust.CustFullName = req.CustFullName;
                cust.Dob = req.Dob;
                cust.BankName = req.BankName;
                cust.BankBranch = req.BankBranch;
                cust.BankAccountNo = req.BankAccountNo;
                cust.Idno = req.IdNo;
                cust.Gender = req.Gender.ToUpper();
                cust.IsMarried = req.IsMarried;
                cust.RefIdentityTypeId = req.RefIdentityTypeId;

                //hapus address lama
                context.CustAddr.RemoveRange(cust.CustAddrs);
            }

            if (req.ListCustAddrs != null && req.ListCustAddrs.ListCustAddr != null)
            {
                foreach (ReqCustAddrObj custAddrObj in req.ListCustAddrs.ListCustAddr)
                {
                    CustAddr newCustAddr = new CustAddr()
                    {
                        CustId = cust.CustId,
                        RefAddrId = custAddrObj.RefAddrId,
                        Address = custAddrObj.Address
                    };

                    cust.CustAddrs.Add(newCustAddr);
                }
            }

            try
            {
                await repository.SaveChangesAsync();
                return cust;
            }
            catch (Exception ex)
            {
                throw new AdInsCustomException(ex.InnerException?.Message ?? ex.Message);
            }
        }
    }
}
