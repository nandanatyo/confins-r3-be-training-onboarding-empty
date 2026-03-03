using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Http;
using VaultSharp.V1.SystemBackend.MFA.Duo;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class GuestTrService : BaseService, IGuestTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IGuestTrObService iGuestTrObService;

        public GuestTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IGuestTrObService iGuestTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iGuestTrObService = iGuestTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddGuest(ReqAddEditGuestObj req)
        {
            ReqByIdNoObj reqByIdNoObj = new ReqByIdNoObj()
            {
                IdNo = req.IdNo
            };

            Guest currentGuest = await iGuestTrObService.GetGuestByIdNo(reqByIdNoObj);
            if (currentGuest != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_ID_NO);
            }

            Guest newGuest = new Guest()
            {
                FullName = req.FullName,
                Email = req.Email,
                IdNo = req.IdNo,
                Phone = req.Phone,
                IsVip = req.IsVip,
                Address = req.Address,
                Zipcode = req.Zipcode,
                Kecamatan = req.Kecamatan,
                Kelurahan = req.Kelurahan,
                City = req.City
            };

            try
            {
                await repository.AddAsync(newGuest);
                await repository.SaveChangesAsync();
            }catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }

        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditGuest(ReqAddEditGuestObj req)
        {
            ReqByIdNoObj reqByIdNoObj = new ReqByIdNoObj()
            {
                IdNo = req.IdNo
            };

            Guest currentGuest = await iGuestTrObService.GetGuestByIdNo(reqByIdNoObj);
            if (currentGuest == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            currentGuest.FullName = req.FullName;
            currentGuest.Email = req.Email;
            currentGuest.IsVip = req.IsVip;
            currentGuest.Address = req.Address;
            currentGuest.Zipcode = req.Zipcode;
            currentGuest.Kecamatan = req.Kecamatan;
            currentGuest.Kelurahan = req.Kelurahan;
            currentGuest.City = req.City;

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }

        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteGuest(ReqDeleteGuestObj req)
        {
            ReqByIdNoObj reqByIdNoObj = new ReqByIdNoObj()
            {
                IdNo = req.IdNo
            };

            Guest currentGuest = await iGuestTrObService.GetGuestByIdNo(reqByIdNoObj);
            if (currentGuest == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            try
            {
                repository.Remove(currentGuest);
                await repository.SaveChangesAsync();
            }catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
            
        }
    }
}
