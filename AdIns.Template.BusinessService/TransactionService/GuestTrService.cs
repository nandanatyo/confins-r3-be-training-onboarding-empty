using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using VaultSharp.V1.SystemBackend.MFA.Duo;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class GuestTrService : BaseService, IGuestTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IGuestTrObService iGuestTrObService;

        public GuestTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IGuestTrObService iGuestTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iGuestTrObService = iGuestTrObService;
        }
        [Decorate(typeof(TransactionHandler))]

        public async Task<Guest> AddGuest(ReqAddGuestObj request)
        {
            Guest currentGuest = await iGuestTrObService.GetGuestByIdNo(new ReqByCodeObj { code = request.IdNo });
            if (currentGuest != null)
                throw new Exception("Id No already exists");

            Guest newGuest = new Guest()
            {
                FullName = request.FullName,
                Email = request.Email,
                IdNo = request.IdNo,
                Phone = request.Phone,
                IsVip = request.IsVip,
                Address = request.Address,
                ZipCode = request.ZipCode,
                Kecamatan = request.Kecamatan,
                Kelurahan = request.Kelurahan,
                City = request.City,
            };

            try
            {
                await repository.AddAsync(newGuest);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }

            return newGuest;
        }

        public async Task<Guest> UpdGuest(ReqUpdGuestObj request)
        {
            Guest currentGuest = await iGuestTrObService.GetGuestByIdNo(new ReqByCodeObj { code = request.IdNo });
            if (currentGuest == null)
                throw new Exception("Id No does not exists");

            currentGuest.FullName = request.FullName;
            currentGuest.Email = request.Email;
            currentGuest.Phone = request.Phone;
            currentGuest.IsVip = request.IsVip;
            currentGuest.Address = request.Address;
            currentGuest.ZipCode = request.ZipCode;
            currentGuest.Kecamatan = request.Kecamatan;
            currentGuest.Kelurahan = request.Kelurahan;
            currentGuest.City = request.City;

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }

            return currentGuest;
        }

        public async Task DelGuest(ReqDelGuestObj request)
        {
            Guest currentGuest = await iGuestTrObService.GetGuestByIdNo(new ReqByCodeObj { code = request.IdNo });
            if (currentGuest == null)
                throw new Exception("Room number does not exists");

            try
            {
                repository.Remove(currentGuest);
                await repository.SaveChangesAsync();
            }

            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}
