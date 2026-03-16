using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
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
    public class GuestTrObService :  BaseService, IGuestTrObService
    {
        private readonly TemplateContext context;
        public GuestTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor) 
        {
            this.context = context;
        }

        public async Task<ResGuestObj> GetGuestObjById(ReqByIdObj req)
        {
            Guest guest = context.Guest.Where(x => x.GuestId == req.id).AsNoTracking().FirstOrDefaultAsync().Result;
            ResGuestObj res = new ResGuestObj();
            res.FullName = guest.FullName;
            res.Email = guest.Email;
            res.IdNo = guest.IdNo;
            res.Phone = guest.Phone;
            res.IsVip = guest.IsVip;
            res.Address = guest.Address;
            res.Zipcode = guest.Zipcode;
            res.Kecamatan = guest.Kecamatan;
            res.Kelurahan = guest.Kelurahan;
            res.City = guest.City;
            return res;
        }

        public async Task<ResGuestObj> GetGuestByIdNo(ReqByIdNoObj req)
        {
            return await context.Guest
                .Where(x => x.IdNo == req.No)
                .Select(x => new ResGuestObj
                {
                    FullName = x.FullName,
                    Email = x.Email,
                    IdNo = x.IdNo,
                    Phone = x.Phone,
                    IsVip = x.IsVip,
                    Address = x.Address,
                    Zipcode = x.Zipcode,
                    Kecamatan = x.Kecamatan,
                    Kelurahan = x.Kelurahan,
                    City = x.City
                })
                .FirstOrDefaultAsync();
        }

        public async Task<Guest> GetGuestByCustId(ReqByIdObj req)
        {
            Guest res = context.Guest.Where(x => x.GuestId == req.id).FirstOrDefaultAsync().Result;
            return res;
        }

        public async Task<Guest> GetById(long guestId)
        {
            return await context.Guest
                .FirstOrDefaultAsync(x => x.GuestId == guestId);
        }

        public async Task<Guest> GetByIdNo(string idNo)
        {
            return await context.Guest
                .FirstOrDefaultAsync(x => x.IdNo == idNo);
        }

        public async Task<bool> HasActiveReservation(long guestId)
        {
            DateTime today = DateTime.UtcNow.Date;

            return await context.Reservation
                .AnyAsync(x =>
                    x.GuestId == guestId &&
                    x.CheckInDt.Date <= today &&
                    x.CheckOutDt.Date >= today
                );
        }
    }
}
