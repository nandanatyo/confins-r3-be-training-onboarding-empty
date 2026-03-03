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

        public GuestTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResGuestObj> GetGuestById(ReqByIdObj req)
        {
            try
            {
                Guest guest = await context.Guests
                    .AsNoTracking()
                    .FirstOrDefaultAsync(g => g.GuestId == req.Id);

                if (guest == null)
                    return null;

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
            catch (Exception ex)
            {
                throw new Exception($"Error getting guest by id: {ex.Message}", ex);
            }
        }

        public async Task<ResGuestObj> GetGuestByIdNo(string idNo)
        {
            try
            {
                Guest guest = await context.Guests
                    .AsNoTracking()
                    .FirstOrDefaultAsync(g => g.IdNo == idNo);

                if (guest == null)
                    return null;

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
            catch (Exception ex)
            {
                throw new Exception($"Error getting guest by id no: {ex.Message}", ex);
            }
        }

        public async Task<ResGuestListObj> GetAllGuests()
        {
            try
            {
                return new ResGuestListObj
                {
                    GuestList = await context.Guests
                        .AsNoTracking()
                        .Select(g => new ResGuestObj
                        {
                            GuestId = g.GuestId,
                            FullName = g.FullName,
                            Email = g.Email,
                            IdNo = g.IdNo,
                            Phone = g.Phone,
                            IsVip = g.IsVip,
                            Address = g.Address,
                            Zipcode = g.Zipcode,
                            Kecamatan = g.Kecamatan,
                            Kelurahan = g.Kelurahan,
                            City = g.City
                        })
                        .ToListAsync()
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting all guests: {ex.Message}", ex);
            }
        }
    }
}
