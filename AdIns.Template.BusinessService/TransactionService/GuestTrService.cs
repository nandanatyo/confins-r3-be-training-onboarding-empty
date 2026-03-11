using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.guest;
using AdIns.Template.Interface.TransactionService;
using Azure.Core;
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
    public class GuestTrService : BaseService, IGuestTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;

        public GuestTrService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor,
            Func<BaseDbContext, IRepository> repository)
            : base(httpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        // ADD
        [Decorate(typeof(TransactionHandler))]
        public async Task AddGuest(ReqAddGuestObj req)
        {
            var existingGuest = await context.Set<Guest>()
                .FirstOrDefaultAsync(x => x.IdNo == req.IdNo);

            if (existingGuest != null)
                throw new Exception("ID NO sudah terdaftar");

            Guest newGuest = new Guest()
            {
                FullName = req.FullName,
                IdNo = req.IdNo,
                Phone = req.Phone,
                Email = req.Email,
                IsVip = req.IsVip,
                Address = req.Address,
                Zipcode = req.Zipcode,
                Kecamatan = req.Kecamatan,
                Kelurahan = req.Kelurahan,
                City = req.City
            };

            await repository.AddAsync(newGuest);
            await repository.SaveChangesAsync();
        }

        // EDIT
        [Decorate(typeof(TransactionHandler))]
        public async Task EditGuest(ReqEditGuestObj req)
        {
            var guest = await context.Set<Guest>()
                .FirstOrDefaultAsync(x => x.GuestId == req.GuestId);

            if (guest == null)
                throw new Exception("Guest tidak ditemukan");

            var duplicateIdNo = await context.Set<Guest>()
                .FirstOrDefaultAsync(x => x.IdNo == req.IdNo && x.GuestId != req.GuestId);

            if (duplicateIdNo != null)
                throw new Exception("ID NO sudah digunakan");

            guest.FullName = req.FullName;
            guest.IdNo = req.IdNo;
            guest.Phone = req.Phone;
            guest.Email = req.Email;
            guest.IsVip = req.IsVip;
            guest.Address = req.Address;
            guest.Zipcode = req.Zipcode;
            guest.Kecamatan = req.Kecamatan;
            guest.Kelurahan = req.Kelurahan;
            guest.City = req.City;

            await repository.SaveChangesAsync();
        }

        // DELETE
        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteGuest(ReqDeleteGuestByIdNoObj req)
        {
            var guest = await context.Set<Guest>()
                .FirstOrDefaultAsync(x => x.IdNo == req.IdNo);

            if (guest == null)
                throw new Exception("ID NO tidak ditemukan");

            context.Remove(guest);
            await context.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteGuestById(ReqByIdObj req)
        {
            Guest guest = await GetGuestByGuestId(req);
            if (guest == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Guest not found" });
            }
            repository.Remove(guest);
            await repository.SaveChangesAsync();
        }

        public async Task<Guest> GetGuestByGuestId(ReqByIdObj req)
        {
            Guest cust = await context.Guest.Where(x => x.GuestId == req.id).AsNoTracking().FirstOrDefaultAsync();

            return cust;
        }
    }
}
