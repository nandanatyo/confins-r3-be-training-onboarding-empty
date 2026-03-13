using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Responses.Guest;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class GuestTrObService : BaseService, IGuestTrObService
    {
        private readonly TemplateContext context;
        public GuestTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListGuestObj> GetAllGuest()
        {
            ResListGuestObj res = new ResListGuestObj();

            res.ListGuestObj = (from g in context.Guest
                                select new ResGuestObj
                                {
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

        public async Task<Guest> GetGuestByIdNo(ReqByIdNoObj req)
        {
            Guest guest = await context.Guest.Where(x => x.IdNo == req.IdNo)
                .FirstOrDefaultAsync();
            return guest;
        }

        public async Task<Guest> GetById(long guestId)
        {
            return await context.Guest
                .FirstOrDefaultAsync(x => x.GuestId == guestId);
        }

    }
}
