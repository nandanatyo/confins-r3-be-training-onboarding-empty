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
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class CustAddrTrService : BaseService, ICustAddrTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IRefAddrTrObService iRefAddrTrObService;
        private readonly IRefIdentityTypeTrObService iRefIdentityTypeTrObService;

        public CustAddrTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository,
            IRefAddrTrObService iRefAddrTrObService,
            IRefIdentityTypeTrObService iRefIdentityTypeTrObService,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefAddrTrObService = iRefAddrTrObService;
            this.iRefIdentityTypeTrObService = iRefIdentityTypeTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Cust> AddEditCustAndCustAddr(ReqAddCustAndCustAddrObj req)
        {
            try
            {
                //if (req == null || req.ListCustAddrObj == null || req.ListCustAddrObj.Count == 0)
                if (req == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.CUST_LIST_DETAIL_EMPTY, new[]
                    {string.IsNullOrEmpty(req.IdNo) ? req.IdNo : ""});
                }
                if (string.IsNullOrEmpty(req.IdNo))
                {
                    throw new AdInsCustomException(ExceptionConstant.IDNO_IS_EMPTY);
                }
                if (string.IsNullOrEmpty(req.RefIdentityTypeId.ToString()))
                {
                    throw new AdInsCustomException(ExceptionConstant.IDENTITY_TYPE_ID_IS_EMPTY);
                }

                var identityTypeId = await context.RefIdentityType.Where(x => x.RefIdentityTypeId == req.RefIdentityTypeId).FirstOrDefaultAsync();

                if (identityTypeId == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.IDENTITY_TYPE_ID_NOT_FOUND, new[] 
                    {req.RefIdentityTypeId.ToString()});
                }

                var cust = await context.Cust.Where(x => x.IdNo == req.IdNo).FirstOrDefaultAsync();

                if (cust == null)
                {
                    Cust newCust = new Cust()
                    {
                        CustFullName = req.CustFullName,
                        Dob = req.Dob,
                        RefIdentityTypeId = req.RefIdentityTypeId,
                        BankName = req.BankName,
                        BankBranch = req.BankBranch,
                        BankAccountNo = req.BankAccountNo,
                        IdNo = req.IdNo,
                        Gender = req.Gender,
                        IsMarried = req.IsMarried,
                    };

                    List<CustAddr> CustAddrList = new List<CustAddr>();

                    if (req.ListCustAddrObj != null && req.ListCustAddrObj.Count != 0)
                    {
                        foreach (var obj in req.ListCustAddrObj)
                        {
                            var refAddrCur = await context.RefAddr.Where(x => x.RefAddrId == obj.RefAddrId)
                                .FirstOrDefaultAsync();
                            if (refAddrCur == null)
                            {
                                throw new AdInsCustomException(ExceptionConstant.REF_ADDR_ID_NOT_FOUND, new[]
                                {obj.RefAddrId.ToString()});
                            }

                            var newCustAddr = new CustAddr()
                            {
                                RefAddrId = obj.RefAddrId,
                                Address = obj.Address,
                            };
                            CustAddrList.Add(newCustAddr);
                        }
                    }

                    newCust.CustAddrs = CustAddrList;
                    await repository.AddAsync(newCust);
                    await repository.SaveChangesAsync();
                    return newCust;
                }
                else
                {
                    cust.CustFullName = req.CustFullName;
                    cust.Dob = req.Dob;
                    cust.RefIdentityTypeId = req.RefIdentityTypeId;
                    cust.BankName = req.BankName;
                    cust.BankBranch = req.BankBranch;
                    cust.BankAccountNo = req.BankAccountNo;
                    cust.IsMarried = req.IsMarried;

                    List<CustAddr> CustAddrList = new List<CustAddr>();

                    if (req.ListCustAddrObj != null && req.ListCustAddrObj.Count != 0)
                    {
                        foreach (var obj in req.ListCustAddrObj)
                        {
                            var refAddrCur = await context.RefAddr.Where(x => x.RefAddrId == obj.RefAddrId).FirstOrDefaultAsync();
                            if (refAddrCur == null)
                            {
                                throw new AdInsCustomException(ExceptionConstant.REF_ADDR_ID_NOT_FOUND, new[]
                                {obj.RefAddrId.ToString()});
                            }
                            var custAddrT = await context.CustAddr.Where(x => x.CustAddrId == obj.CustAddrID).FirstOrDefaultAsync();

                            if (custAddrT == null)
                            {
                                var newCustAddr = new CustAddr()
                                {
                                    RefAddrId = obj.RefAddrId,
                                    Address = obj.Address,
                                };
                                CustAddrList.Add(newCustAddr);
                            }
                            else
                            {
                                custAddrT.RefAddrId = obj.RefAddrId;
                                custAddrT.Address = obj.Address;
                            }
                        }
                    }

                    if (CustAddrList.Count > 0)
                    {
                        foreach (var obj in CustAddrList)
                        {
                            cust.CustAddrs.Add(obj);
                        }
                    }
                    await repository.SaveChangesAsync();
                    return cust;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteCustAndCustAddr(ReqByCodeObj req)
        {
            try
            {
                ReqByCodeObj reqById = new ReqByCodeObj() { Code = req.Code };

                Cust cust = await context.Cust.Where(x => x.IdNo == reqById.Code).FirstOrDefaultAsync();

                if (cust == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.CUST_NOT_FOUND, new[]
                    {reqById.Code});
                }

                List<CustAddr> CustAddrList = await context.CustAddr.Where(x => x.CustId == cust.CustId).ToListAsync();

                context.CustAddr.RemoveRange(CustAddrList);
                context.Cust.Remove(cust);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
