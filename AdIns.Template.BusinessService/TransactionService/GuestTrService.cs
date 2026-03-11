using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Foundation.DTO.Response.Cust;
using AdIns.Template.Common;
using AdIns.Template.Common.Exceptions;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.Guest;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class GuestTrService : BaseService, IGuestTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IGuestTrObService iGuestTrObService;

        public GuestTrService(
            TemplateContext context,
            IHttpContextAccessor accessor,
            Func<BaseDbContext, IRepository> repository,
            IGuestTrObService iGuestTrObService
        ) : base(accessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iGuestTrObService = iGuestTrObService;
        }

        // ADD GUEST
        [Decorate(typeof(TransactionHandler))]
        public async Task<ResGuestObj> AddGuest(ReqAddGuestObj req)
        {
            await ValidateGuest(req, null);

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

            await repository.AddAsync(newGuest);
            await repository.SaveChangesAsync();

            return await MapToResponse(newGuest.GuestId);
        }
        
        // EDIT GUEST
        [Decorate(typeof(TransactionHandler))]
        public async Task<ResGuestObj> EditGuest(ReqEditGuestObj req)
        {
            Guest existingGuest = await iGuestTrObService.GetById(req.GuestId);

            if (existingGuest == null)
                throw new BusinessException(ExceptionConstant.GUEST_NOT_FOUND);

            await ValidateGuest(req, req.GuestId);

            existingGuest.FullName = req.FullName;
            existingGuest.Email = req.Email;
            existingGuest.IdNo = req.IdNo;
            existingGuest.Phone = req.Phone;
            existingGuest.IsVip = req.IsVip;
            existingGuest.Address = req.Address;
            existingGuest.Zipcode = req.Zipcode;
            existingGuest.Kecamatan = req.Kecamatan;
            existingGuest.Kelurahan = req.Kelurahan;
            existingGuest.City = req.City;

            await repository.SaveChangesAsync();

            return await MapToResponse(existingGuest.GuestId);
        }

        // VALIDATION
        private async Task ValidateGuest(ReqAddGuestObj req, long? editingGuestId)
        {
            Guest existingGuest = await iGuestTrObService.GetByIdNo(req.IdNo);

            if (existingGuest != null && existingGuest.GuestId != editingGuestId)
                throw new BusinessException(ExceptionConstant.DUPLICATE_ID_NO);
        }

        // MAPPING
        private async Task<ResGuestObj> MapToResponse(long guestId)
        {
            var guest = await context.Guest
                .FirstOrDefaultAsync(x => x.GuestId == guestId);

            return new ResGuestObj
            {
                GuestId = guest.GuestId,
                FullName = guest.FullName,
                Email = guest.Email,
                IdNo = guest.IdNo,
                Phone = guest.Phone,
                IsVip = guest.IsVip,
                Address = guest.Address,
                Zipcode = guest.Zipcode,
                Kecamatan = guest.Kecamatan,
                Kelurahan = guest.Kelurahan,
                City = guest.City
            };
        }

        // DELETE
        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteGuest(ReqGetByIdObj req)
        {
            Guest guest = await iGuestTrObService.GetById(req.Id);

            if (guest == null)
                throw new BusinessException(ExceptionConstant.GUEST_NOT_FOUND);

            bool hasReservation =
                await iGuestTrObService.HasReservation(req.Id);

            if (hasReservation)
                throw new AdInsCustomException(ExceptionConstant.GUEST_HAS_RESERVATION);

            repository.Remove(guest);
            await repository.SaveChangesAsync();
        }
    }
}