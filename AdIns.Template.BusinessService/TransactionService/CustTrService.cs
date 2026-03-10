using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.DTO.Response.CustAddr;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.CustAddr;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class CustTrService : BaseService, ICustTrService
    {
        private TemplateContext context;
        private IRepository repository;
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
            //Cari Cust
            ReqByNameObj reqByNameObj = new ReqByNameObj()
            {
                name = req.FullName
            };

            //Cek ada Cust
            Cust exist = iCustTrObService.GetCustByFullName(reqByNameObj).Result;
            if (exist != null) 
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
            }

            //Cek CustAddr
            if(req.ListCustAddr == null || req.ListCustAddr.ListCustAddr == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    new[] {"ListCustAddrs or ListCustAddr is null"} );
            }

            //Buat Cust
            Cust newCust = new Cust();
            newCust.FullName = req.FullName;
            newCust.DateOfBirth = req.DateOfBirth;
            newCust.BankName = req.BankName;
            newCust.BankBranch = req.BankBranch;
            newCust.BankAccountNo = req.BankAccountNo;
            newCust.IdNo = req.IdNo;
            newCust.Gender = req.Gender;
            newCust.Is_Married = req.Is_Married;
            newCust.RefIdentityTypeId = req.RefIdentityTypeId;

            //Masukin CustAddr ke List
            List<ReqCustAddrObj> listReq = req.ListCustAddr.ListCustAddr;
            foreach (ReqCustAddrObj reqCustAddrObj in listReq) 
            {
                CustAddr newCustAddr = new CustAddr()
                {
                    Address = reqCustAddrObj.Address,
                    RefAddrId = reqCustAddrObj.RefAddrId,
                };

                //Tambahkan new CustAddr ke new Cust
                newCust.CustAddrs.Add(newCustAddr);
            }

            try
            {
                await repository.AddAsync( newCust );
                await repository.SaveChangesAsync();
                return newCust;
            }
            catch (Exception ex) 
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Cust> AddEditCust(ReqAddEditCustObj req)
        {
            Cust cust;

            //CEK apakah CustId ada
            if (req.CustId != 0)
            {
                ReqByIdObj reqByIdObj = new ReqByIdObj()
                {
                    id = req.CustId,
                };
                cust = await iCustTrObService.GetCustByCustId(reqByIdObj);

                //Kalau CustId tidak ditemukan
                if (cust == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                        new[] { "CustId not found" });
                }

                //EDIT DATA
                

                cust.FullName = req.FullName;
                cust.DateOfBirth = req.DateOfBirth;
                cust.BankName = req.BankName;
                cust.BankBranch = req.BankBranch;
                cust.BankAccountNo = req.BankAccountNo;
                cust.IdNo = req.IdNo;
                cust.Gender = req.Gender;
                cust.Is_Married = req.Is_Married;
                cust.RefIdentityTypeId = req.RefIdentityTypeId;
                
                
            }
            else
            {
                //CEK DUPLICATE NAME (hanya saat ADD)
                ReqByNameObj reqByNameObj = new ReqByNameObj()
                {
                    name = req.FullName
                };

                Cust exist = await iCustTrObService.GetCustByFullName(reqByNameObj);
                if (exist != null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
                }

                //ADD BARU
                cust = new Cust()
                {
                    FullName = req.FullName,
                    DateOfBirth = req.DateOfBirth,
                    BankName = req.BankName,
                    BankBranch = req.BankBranch,
                    BankAccountNo = req.BankAccountNo,
                    IdNo = req.IdNo,
                    Gender = req.Gender,
                    Is_Married = req.Is_Married,
                    RefIdentityTypeId = req.RefIdentityTypeId
                };

                await repository.AddAsync(cust);
            }

            //Tambah CustAddr
            if (req.ListCustAddr != null || req.ListCustAddr.ListCustAddr != null) {
                foreach (ReqCustAddrObj addr in req.ListCustAddr.ListCustAddr)
                {
                    CustAddr newAddr = new CustAddr()
                    {
                        Address = addr.Address,
                        RefAddrId = addr.RefAddrId,
                        CustId = cust.CustId
                    };
                    cust.CustAddrs.Add(newAddr);
                }
            }

            try
            {
                await repository.SaveChangesAsync();
                return cust;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.ToString());
            }
        }
    }
}
