using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class CustTrService : BaseService, ICustTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        
        public CustTrService(TemplateContext context, Func<BaseDbContext,IRepository> repository, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Cust> AddEditCustAndCustAddr(ReqAddCustAndCustAddrObj req)
        {
            try
            {
                //validasi customerAddr
                if(req == null || req.listCustAddr == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.CUST_ADDR_EMPTY);
                }
                 Cust cust = await context.Cust.Where(x => x.CustFullName == req.CustFullName).FirstOrDefaultAsync();

                if(cust == null)
                {
                    //add customer
                    Cust newCust = new Cust()
                    {
                        CustFullName = req.CustFullName,
                        Dob = req.Dob,
                        BankName = req.BankName,
                        BankAccountNo = req.BankAccountNo,
                        BankBranch = req.BankBranch,
                        Id_No = req.IdNo,
                        Gender = req.Gender,
                        IsMarried = req.IsMarried,
                        RefIdentityTypeId = req.RefIdentityTypeId
                        
                    };
                    List<CustAddr> CustAddrList = new List<CustAddr>();
                    foreach (var obj in req.listCustAddr )
                    {
                        CustAddr custAddr = new CustAddr()
                        {
                            Address = obj.Address,
                            ReffAddrId = obj.refAddrId
                            
                        };
                        CustAddrList.Add(custAddr);
                    }
                    
                    newCust.Cust_CustAddr = CustAddrList;
                    
                    
                    
                    await repository.AddAsync(newCust);
                    await repository.SaveChangesAsync();
                    return newCust;

                }
                else
                {
                    // update customer range (delete and add)
                   
                    cust.CustFullName = req.CustFullName;
                    cust.Dob = req.Dob;
                    cust.BankName = req.BankName;
                    cust.BankBranch = req.BankBranch;
                    cust.BankAccountNo = req.BankAccountNo;
                    cust.Id_No = req.IdNo;
                    cust.Gender = req.Gender;
                    cust.IsMarried = req.IsMarried;
                    cust.RefIdentityTypeId = req.RefIdentityTypeId;

                    // delete address
                    List<CustAddr> listCustAddr = await context.CustAddr.Where(x => x.CustId == cust.CustId).ToListAsync();
                    context.CustAddr.RemoveRange(listCustAddr);

                    // add address updated
                    List<CustAddr> CustAddrList = new List<CustAddr>();
                    foreach (var obj in req.listCustAddr)
                    {
                        CustAddr custAddr = new CustAddr()
                        {
                            Address = obj.Address,
                            ReffAddrId = obj.refAddrId,
                        };
                        CustAddrList.Add(custAddr);
                    }
                    cust.Cust_CustAddr = CustAddrList;
                    await repository.SaveChangesAsync();
                    return cust;
                }
               

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public async Task DeleteCustAndCustAddr(ReqByCodeObj req)
        {
            try
            {
                ReqByCodeObj reqByCode = new ReqByCodeObj()
                {
                    Code = req.Code
                };
                Cust cust = await context.Cust.Where(x => x.CustFullName == reqByCode.Code).FirstOrDefaultAsync();
                if(cust == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.CUSTOMER_NOT_FOUND);
                }

                List<CustAddr> custAddr = await context.CustAddr.Where(x => x.CustId == cust.CustId).ToListAsync();
                context.RemoveRange(custAddr);
                context.Remove(cust);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

    }
}
