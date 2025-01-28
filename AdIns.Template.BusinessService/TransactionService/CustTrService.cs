using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.CustomObj;
using AdIns.Template.DTO.Request.General;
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
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly ICustTrObService iCustTrObService;
        public CustTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, ICustTrObService iCustTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCustTrObService = iCustTrObService;
        }
        [Decorate(typeof(TransactionHandler))]
        public async Task AddCustAndCustAddr(ReqAddCustAndListCustAddrObj request)
        {
            //Validasi customer
            ReqByNameObj reqByName = new ReqByNameObj()
            {
                Name = request.CustFullName
            };

            Cust existingCust = iCustTrObService.GetCustByCustFullName(reqByName).Result;

            if (existingCust != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
            }

            //Validasi ListCustAddrs
            if (request.ListCustAddrs == null || request.ListCustAddrs.ListCustAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "ListCustAddrs or ListCustAddr is null" });
            }  

            if (request.CustFullName == "hans")
            {
                throw new Exception("Ga boleh hans");
            }

            //Buat model baru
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
                RefIdentityTypeId = request.RefIdentityTypeId,
            };

            List<CustAddrObj> listReq = request.ListCustAddrs.ListCustAddr;
            
            // Cust_Addr
            foreach (CustAddrObj custAddrObj in listReq)
            {
                CustAddr newAddr = new CustAddr()
                {
                    CustId = custAddrObj.CustId,
                    RefAddrId = custAddrObj.RefAddrId,
                    Address = custAddrObj.Address
                };
                newCust.Cust_Addrs.Add(newAddr);
            }

            await repository.AddAsync(newCust);
            await repository.SaveChangesAsync();
        }


        [Decorate(typeof(TransactionHandler))]
        public async Task EditCustAndCustAddr(ReqAddCustAndListCustAddrObj request)
        {

            Cust currCust = await iCustTrObService.GetCustByCustIdNo(request.IdNo);

            if (currCust == null)
            {
                string[] err = { "Customer with name " + request.IdNo + " not found." };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            if (request.ListCustAddrs == null || request.ListCustAddrs.ListCustAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "ListCustAddrs or ListCustAddr is null" });
            }

            currCust.CustFullName = request.CustFullName;
            currCust.Dob = request.Dob;
            currCust.BankName = request.BankName;
            currCust.BankBranch = request.BankBranch;
            currCust.BankAccountNo = request.BankAccountNo;
            currCust.IdNo = request.IdNo;
            currCust.Gender = request.Gender;
            currCust.IsMarried = request.IsMarried;
            currCust.RefIdentityTypeId = request.RefIdentityTypeId;

            List<CustAddrObj> listReq = request.ListCustAddrs.ListCustAddr;
            List<CustAddr> listCustAddr = (from ca in context.Cust_Addr
                                          join cust in context.Cust on ca.CustId equals cust.CustId
                                          where cust.IdNo == request.IdNo
                                          select ca).ToList();
            foreach (CustAddr custAddr in listCustAddr)
            {
                repository.Remove(custAddr);
            }
                //currCust.Cust_Addrs.Clear();
        
            await repository.SaveChangesAsync();

            foreach (CustAddrObj custAddrObj in listReq)
            {
                CustAddr newAddr = new CustAddr()
                {
                    CustId = currCust.CustId,
                    RefAddrId = custAddrObj.RefAddrId,
                    Address = custAddrObj.Address
                };
                currCust.Cust_Addrs.Add(newAddr);
            }

            await repository.SaveChangesAsync();
        }

    }
}
