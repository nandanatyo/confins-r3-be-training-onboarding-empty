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

        public async Task<Guest> GetGuestByGuestId(ReqByIdObj req)
        {
            Guest guest = context.Guest.Where(x => x.GuestId == req.id).FirstOrDefaultAsync().Result;
            return guest;
        }

        public async Task<ResGuestObj> GetGuestById(ReqByIdObj req)
        {
            ResGuestObj guest = await (from r in context.Guest
                                       where r.GuestId == req.id

                                       select new ResGuestObj
                                      {
                                          GuestId = r.GuestId,
                                          FullName = r.FullName,
                                          Email = r.Email,
                                          IdNo = r.IdNo,
                                          Phone = r.Phone,
                                          IsVip = r.IsVip,
                                          Address = r.Address,
                                          Zipcode = r.Zipcode,
                                          Kecamatan = r.Kecamatan,
                                          Kelurahan = r.Kelurahan,
                                          City = r.City
                                      }).FirstOrDefaultAsync();

            return guest;
        }

        public async Task<ResGuestListObj> GetAllGuests()
        {
            ResGuestListObj res = new ResGuestListObj();

            res.ListGuestObj = (from r in context.Guest

                               select new ResGuestObj
                               {
                                   GuestId = r.GuestId,
                                   FullName= r.FullName,
                                   Email= r.Email,
                                   IdNo = r.IdNo,
                                   Phone = r.Phone,
                                   IsVip = r.IsVip,
                                   Address = r.Address,
                                   Zipcode = r.Zipcode,
                                   Kecamatan = r.Kecamatan,
                                   Kelurahan = r.Kelurahan,
                                   City = r.City

                               }).ToList();
            return res;
        }
        public async Task<ResGuestListObj> GetAllGuestByReservationNo(ReqByNameObj req)
        {
            ResGuestListObj guest = new ResGuestListObj();

            guest.ListGuestObj =  (from r in context.Guest
                                     join rt in context.Reservation
                                     on r.GuestId equals rt.GuestId
                                     where rt.ReservationIdNo == req.name
                                     select new ResGuestObj
                                     {
                                         GuestId = r.GuestId,
                                         FullName = r.FullName,
                                         Email = r.Email,
                                         IdNo = r.IdNo,
                                         Phone = r.Phone,
                                         IsVip = r.IsVip,
                                         Address = r.Address,
                                         Zipcode = r.Zipcode,
                                         Kecamatan = r.Kecamatan,
                                         Kelurahan = r.Kelurahan,
                                         City = r.City
                                     }).ToList();

            return guest;
        }
    }
}
