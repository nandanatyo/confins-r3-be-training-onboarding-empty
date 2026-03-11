using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.Guest;
using AdIns.Template.DTO.Response.Room;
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

        public async Task<Guest> GetGuestByName(ReqByNameObj req)
        {
            Guest guest = context.Guest.Where(x => x.FullName == req.name).FirstOrDefaultAsync().Result;
            return guest;
        }

        public async Task<Guest> GetGuestByIdNo(ReqGetGuestByIdNo req)
        {
            Guest guest = context.Guest.Where(x=>x.IdNo == req.IdNo).FirstOrDefaultAsync().Result;
            return guest;
        }

        public async Task<Guest> GetGuestDeleteByIdNo(ReqDeleteByIdObj req)
        {
            Guest guest = context.Guest.Where(x => x.IdNo == req.Id).FirstOrDefaultAsync().Result;
            return guest;
        }


        public async Task<ResGuestObj> GetGuestById(ReqByIdObj req)
        {
            ResGuestObj guest = await (from g in context.Guest
                                       where g.GuestId == req.id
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

                                       }).FirstOrDefaultAsync();
            return guest;
        }

        public async Task<ResGuestListObj> GetAllGuests()
        {
            ResGuestListObj res = new ResGuestListObj();

            res.ListGuestObj = (from g in context.Guest
                            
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

                               }).ToList();
            return res;
        }

        public async Task<ResGuestListObj> GetAllGuestsByReservation(ReqByNameObj req)
        {
            ResGuestListObj res = new ResGuestListObj();
            res.ListGuestObj = (from g in context.Guest
                                       join r in context.Reservation
                                       on g.GuestId equals r.GuestId
                                       where r.ReservationIdNo == req.name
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

                                       }).ToList();
            return res;
        }
    }
}
