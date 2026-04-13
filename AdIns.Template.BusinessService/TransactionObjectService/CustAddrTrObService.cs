using AdIns.Core.Service;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.Product;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class CustAddrTrObService : BaseService, ICustAddrTrObService
    {
        private readonly TemplateContext context;

        public CustAddrTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor) 
        {
            this.context = context;
        }

        public async Task<ResListCustAddrObj> GetAllCustAddrListByCustId(ReqByIdObj req)
        {
            ResListCustAddrObj res = new ResListCustAddrObj();
            res.ListCustAddr = (from x in context.CustAddr
                                where x.CustId == req.id
                                select new CustAddrObj
                                {
                                    CustAddrId = x.CustId,
                                    CustId = x.CustId,
                                    RefAddrId = x.RefAddrId,
                                    Address = x.Address,
                                }).AsNoTracking().ToList();
            return res;
        }

        public async Task<ResListCustObj> GetAllCustList()
        {
            ResListCustObj res = new ResListCustObj();
            res.ListCust = (from p in context.Cust
                               select new CustObj
                               {
                                   CustId = p.CustId,
                                   CustFullName = p.CustFullName,
                                   Dob = p.Dob,
                                   RefIdentityTypeId = p.RefIdentityTypeId,
                                   BankName = p.BankName,
                                   BankBranch = p.BankBranch,
                                   BankAccountNo = p.BankAccountNo,
                                   IdNo = p.IdNo,
                                   Gender = p.Gender,
                                   IsMarried = p.IsMarried,
                                   //ListCustAddr = (List<CustAddrObj>)p.CustAddrs
                               }).AsNoTracking().ToList();
            return res;
        }

        public async Task<Cust> GetCustByCustId(ReqByIdObj req)
        {
            var result = context.Cust.Where(x => x.CustId == req.id)
                .AsNoTracking()
                .FirstOrDefaultAsync()
                .Result;

            if (result == null)
            {
                throw new AdInsCustomException(
                    ExceptionConstant.CUST_NOT_FOUND,
                    new[] { req.id.ToString() });
            }

            return await Task.FromResult(result);
        }

        public async Task<Cust> GetCustByIdNo(ReqByCodeObj req)
        {
            var result = context.Cust.Where(x => x.IdNo == req.Code)
                .AsNoTracking()
                .FirstOrDefaultAsync()
                .Result;

            if (result == null)
            {
                throw new AdInsCustomException(
                    ExceptionConstant.CUST_NOT_FOUND,
                    new[] { req.Code.ToString() });
            }

            return await Task.FromResult(result);
        }
    }
}
