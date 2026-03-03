using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Guest;
using AdIns.Template.DTO.Response.Room;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class GuestTrObService : BaseService, IGuestTrObService
    {
        private readonly TemplateContext context;

        public GuestTrObService(TemplateContext _context,
            IHttpContextAccessor _iHttpContextAccessor
        ) : base(_iHttpContextAccessor)
        {
            this.context = _context;
        }

        public async Task<Guest> GetGuest(ReqByIdObj req)
        {
            return context.Guest.Where(a => a.GuestId == req.Id)
                .FirstOrDefaultAsync().Result;
        }

        public async Task<ResListGuestObj> GetAllGuests()
        {
            ResListGuestObj response = new ResListGuestObj()
            {
                ListGuest = (from a in context.Guest
                             select new ResGuestObj
                             {
                                 GuestId = a.GuestId,
                                 FullName = a.FullName,
                                 Email = a.Email,
                                 IdNo = a.IdNo,
                                 Phone = a.Phone,
                                 IsVIP = a.IsVIP,
                                 Address = a.Address,
                                 Kecamatan = a.Kecamatan,
                                 Kelurahan = a.Kelurahan,
                                 City = a.City
                             }).ToList()
            };

            return response;
        }

        public async Task<Guest> GetGuestByIdNo(string IdNo)
        {
            return context.Guest.Where(a => a.IdNo == IdNo)
                .FirstOrDefaultAsync().Result;
        }
    }
}
