using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.Guest;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class GuestTrObService : BaseService, IGuestTrObService
    {
        private readonly TemplateContext context;

        public GuestTrObService(
            TemplateContext context,
            IHttpContextAccessor accessor
        ) : base(accessor)
        {
            this.context = context;
        }

        public async Task<Guest> GetGuestByName(ReqByNameObj req)
        {
            return await context.Guest
                .FirstOrDefaultAsync(x => x.FullName == req.Name);
        }

        public async Task<ResGuestObj> GetGuestById(long guestId)
        {
            return await context.Guest
                .Where(g => g.GuestId == guestId)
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
                .FirstOrDefaultAsync();
        }

        public async Task<Guest> GetGuestByIdNo(ReqGetGuestByIdNo req)
        {
            return await context.Guest
                .FirstOrDefaultAsync(x => x.IdNo == req.IdNo);
        }

        public async Task<ResGuestListObj> GetAllGuests()
        {
            ResGuestListObj res = new ResGuestListObj();

            res.ListGuestObj = await context.Guest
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
                .ToListAsync();

            return res;
        }

        public async Task<ResGuestListObj> GetAllGuestsByReservation(ReqByNameObj req)
        {
            ResGuestListObj res = new ResGuestListObj();

            res.ListGuestObj = await (from g in context.Guest
                                      join r in context.Reservation
                                      on g.GuestId equals r.GuestId
                                      where r.ReservationIdNo == req.Name
                                      select new ResGuestObj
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
                                      }).ToListAsync();

            return res;
        }

        public async Task<Guest> GetGuestDeleteByIdNo(ReqDeleteById req)
        {
            return await context.Guest
                .FirstOrDefaultAsync(x => x.IdNo == req.Id);
        }
    }
}