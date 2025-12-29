using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.CustomObj;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.OrderD;
using AdIns.Template.DTO.Response.Product;
using AdIns.Template.DTO.Response.Wishlist;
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
    public class CustTrObService : BaseService, ICustTrObService
    {
        private readonly TemplateContext context;

        public CustTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Cust> GetCustByCustId(ReqByIdObj req)
        {
            Cust cust = await context.Cust.Where(x => x.CustId == req.Id).AsNoTracking().FirstOrDefaultAsync();

            return cust;
        }

        public async Task<CustAddr> GetCustAddrByCustId(ReqByIdObj req)
        {
            CustAddr custaddr = await context.CustAddr.Where(x => x.CustId == req.Id).AsNoTracking().FirstOrDefaultAsync();

            return custaddr;
        }

        public async Task<Cust> GetCustByCustIdForUpdate(ReqByIdObj req)
        {
            Cust cust = await context.Cust.Where(x => x.CustId == req.Id).FirstOrDefaultAsync();

            return cust;
        }

        public async Task<Cust> GetCustByCustFullName(ReqByNameObj req)
        {
            Cust cust = context.Cust.Where(x => x.CustFullName == req.Name).FirstOrDefaultAsync().Result;

            return cust;
        }

        public async Task<Cust> GetCustByCustIdNo(ReqByIdNoObj req)
        {
            Cust cust = await context.Cust.Where(x => x.IdNo == req.IdNo).FirstOrDefaultAsync();

            return cust;
        }

        public async Task<Cust> GetCustGenderByCustId(ReqByIdObj req)
        {
            Cust custGender = await context.Cust.Where(x => x.CustId == req.Id).FirstOrDefaultAsync();
            return custGender;
        }

        public async Task<ResListCustObj> GetAllCustDataByRefIdentityTypeId(ReqByIdObj req)
        {
            ResListCustObj res = new ResListCustObj();
            res.ListCustObj = (from c in context.Cust
                               where c.RefIdentityTypeId == req.Id
                               select new CustObj
                               {
                                   CustId = c.CustId,
                                   CustFullName = c.CustFullName,
                                   Dob = c.Dob,
                                   IdNo = c.IdNo,
                                   Gender = c.Gender,
                                   IsMarried = c.IsMarried,
                                   RefIdentityTypeId = c.RefIdentityTypeId
                               }).ToList();
            return res;
        }

        public async Task<ResListCustAndCustAddrObj> GetCustAndCustAddrData()
        {
            ResListCustAndCustAddrObj res = new ResListCustAndCustAddrObj();

            res.ListCustAndCustAddrObj = await (from c in context.Cust
                                                join addr in context.CustAddr on c.CustId equals addr.CustId into addrGroup
                                                select new ResCustAndCustAddrObj
                                                {
                                                    CustId = c.CustId,
                                                    CustFullName = c.CustFullName,
                                                    Dob = c.Dob,
                                                    BankName = c.BankName,
                                                    BankBranch = c.BankBranch,
                                                    BankAccountNo = c.BankAccountNo,
                                                    IdNo = c.IdNo,
                                                    Gender = c.Gender,
                                                    IsMarried = c.IsMarried,
                                                    RefIdentityTypeId = c.RefIdentityTypeId,
                                                    CustAddrs = addrGroup.Select(addr => new ResCustAddrObj
                                                    {
                                                        CustId = addr.CustId,
                                                        RefAddrId = addr.RefAddrId,
                                                        Address = addr.Address
                                                    }).ToList()
                                                }).ToListAsync();

            return res;
        }

        public async Task<ResCustAndCustAddrObj> GetAllCustDataByCustId(ReqByIdObj req)
        {
            ResCustAndCustAddrObj customerData = await (from c in context.Cust
                                      join refType in context.RefIdentityType on c.RefIdentityTypeId equals refType.RefIdentityTypeId into refTypeGroup
                                      from refType in refTypeGroup.DefaultIfEmpty()
                                      join addr in context.CustAddr on c.CustId equals addr.CustId into addrGroup
                                      where c.CustId == req.Id
                                      select new ResCustAndCustAddrObj
                                      {
                                          CustId = c.CustId,
                                          CustFullName = c.CustFullName,
                                          Dob = c.Dob,
                                          BankName = c.BankName,
                                          BankBranch = c.BankBranch,
                                          BankAccountNo = c.BankAccountNo,
                                          IdNo = c.IdNo,
                                          Gender = c.Gender,
                                          IsMarried = c.IsMarried,
                                          RefIdentityTypeName = refType.IdentityTypeName,

                                          CustAddrs = addrGroup.Select(addr => new ResCustAddrObj
                                          {
                                              CustId = addr.CustId,
                                              RefAddrId = addr.RefAddrId,
                                              Address = addr.Address
                                          }).ToList()
                                      }).AsNoTracking().FirstOrDefaultAsync();

            return customerData;
        }

        public async Task<ResCustAndCustAddrObj> GetAllCustAddrByCustId(ReqByIdObj req)
        {
            var customerData = await (
                from c in context.Cust
                join ca in context.CustAddr on c.CustId equals ca.CustId
                join r in context.RefAddr on ca.RefAddrId equals r.RefAddrId
                where c.CustId == req.Id
                select new
                {
                    Cust = c,
                    CustAddr = ca,
                    RefAddr = r
                }
            )
            .AsNoTracking()
            .ToListAsync();

            var firstRecord = customerData.First();

            var result = new ResCustAndCustAddrObj
            {
                CustId = firstRecord.Cust.CustId,
                CustFullName = firstRecord.Cust.CustFullName,
                Dob = firstRecord.Cust.Dob,
                BankName = firstRecord.Cust.BankName,
                BankBranch = firstRecord.Cust.BankBranch,
                BankAccountNo = firstRecord.Cust.BankAccountNo,
                IdNo = firstRecord.Cust.IdNo,
                Gender = firstRecord.Cust.Gender,
                IsMarried = firstRecord.Cust.IsMarried,

                CustAddrs = customerData.Select(cu => new ResCustAddrObj
                {
                    CustId = cu.CustAddr.CustId,
                    RefAddrId = cu.CustAddr.RefAddrId,
                    Address = cu.CustAddr.Address
                }).ToList(),

                RefAddrs = customerData.Select(r => new RefAddrObj
                {
                    RefAddrCode = r.RefAddr.RefAddrCode,
                    RefAddrName = r.RefAddr.RefAddrName
                }).ToList()
            };

            return result;
        }

        public async Task<ResCheckIdNoObj> CheckCustIdNo(ReqByIdObj req)
        {
            var order = await context.OrderH
                .Where(o => o.OrderHId == req.Id)
                .FirstOrDefaultAsync();

            if (order == null)
                throw new Exception("Order tidak ditemukan.");

            var cust = await context.Cust
                .Where(c => c.CustId == order.CustId)
                .FirstOrDefaultAsync();

            if (cust == null)
                throw new Exception("Customer tidak ditemukan.");

            var response = new ResCheckIdNoObj
            {
                IsValid = cust.IdNo?.Length == 16
            };

            if (!response.IsValid)
            {
                response.OrderStat = CommonConstant.ORD_STAT_CANCELED;
                response.Notes = CommonConstant.ORD_NOTES_CANCELED_IDNO;
            }

            return response;
        }

        public async Task<ReqGetCustAndWishlistDataByCustName> GetCustAndWishlistDataByCustName(ReqByNameObj req)
        {
            ReqGetCustAndWishlistDataByCustName custData = await context.Cust
                                                .Where(c => c.CustFullName.Contains(req.Name))
                                                .Select(c => new ReqGetCustAndWishlistDataByCustName
                                                {
                                                    CustId = c.CustId,
                                                    CustFullName = c.CustFullName,
                                                    Dob = c.Dob,
                                                    BankName = c.BankName,
                                                    BankBranch = c.BankBranch,
                                                    BankAccountNo = c.BankAccountNo,
                                                    IdNo = c.IdNo,
                                                    Gender = c.Gender,
                                                    IsMarried = c.IsMarried,
                                                    RefIdentityTypeId = c.RefIdentityTypeId,

                                                    ListWishlist = context.Wishlist
                                                        .Where(w => w.CustId == c.CustId)
                                                        .Select(w => new WishlistObj
                                                        {
                                                            CustId = w.CustId,
                                                            ProductId = w.ProductId
                                                        }).ToList()
                                                })
                                                .FirstOrDefaultAsync();
            return custData;
        }

    }
}
