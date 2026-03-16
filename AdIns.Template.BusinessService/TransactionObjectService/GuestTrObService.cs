using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Guest;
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
    public class GuestTrObService : BaseService, IGuestTrObService
    {
        private readonly TemplateContext context;
        public GuestTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAssesor)
            : base(iHttpContextAssesor)
        {
            this.context = context;
        }

        public async Task<bool> Exists(ReqByIdObj req)
        {
            var exists = await context.Guests.AnyAsync(x => x.GuestId == req.id);

            return exists;
        }
        // pengecekan add
        public async Task<bool> IdNoExists(ReqByCodeObj req)
        {
            return await context.Guests
                .AnyAsync(x => x.IdNo == req.code);
        }

        // pengecekan update
        public async Task<bool> IdNoExists(ReqByCodeObj ReqCode, ReqByIdObj ReqId)
        {
            return await context.Guests
                .AnyAsync(x => x.IdNo == ReqCode.code && x.GuestId != ReqId.id);
        }

        public async Task<Guest> GetById(ReqByIdObj req)
        {
            var guest = await context.Guests.FirstOrDefaultAsync(x => x.GuestId == req.id);
            return guest;
        }

        public async Task Insert(Guest guest)
        {
            context.Guests.AddAsync(guest);
            await context.SaveChangesAsync();
        }

        public async Task Remove(Guest guest)
        {
            context.Guests.Remove(guest);
            await context.SaveChangesAsync();
        }

        public async Task Update(Guest guest)
        {
            context.Guests.Update(guest);
            await context.SaveChangesAsync();
        }

        public async Task<ResGuestObj> GetGuestById(long id)
        {
            var guest = await context.Guests
                .Where(x => x.GuestId == id)
                .Select(x => new ResGuestObj
                {
                    GuestId = x.GuestId,
                    FullName = x.FullName,
                    Email = x.Email,
                    IdNo = x.IdNo,
                    Phone = x.Phone,
                    IsVip = x.IsVip,
                    Address = x.Address,
                    ZipCode = x.ZipCode,
                    Kecamatan = x.Kecamatan,
                    Kelurahan = x.Kelurahan,
                    City = x.City
                })
                .FirstOrDefaultAsync();

            return guest;
        }

        public async Task<ResListGuestObj> GetAllGuest()
        {
            var guests = await context.Guests
                .Select(g => new ResGuestObj
                {
                    GuestId = g.GuestId,
                    FullName = g.FullName,
                    Email = g.Email,
                    IdNo = g.IdNo,
                    Phone = g.Phone,
                    IsVip = g.IsVip,
                    Address = g.Address,
                    ZipCode = g.ZipCode,
                    Kecamatan = g.Kecamatan,
                    Kelurahan = g.Kelurahan,
                    City = g.City
                })
                .ToListAsync();

            return new ResListGuestObj
            {
                ListGuestObj = guests
            };
        }

    }
}
