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

        public async Task<Guest> GetGuestByIdNo(ReqByCodeObj req)
        {
            Guest guest = context.Guest.Where(x => x.IdNo == req.code).FirstOrDefaultAsync().Result;
            return guest;
        }
        
        public async Task<Guest> GetGuestById(ReqByIdObj req)
        {
            Guest guest = context.Guest.Where(x => x.GuestId == req.id).FirstOrDefaultAsync().Result;
            return guest;
        }
        
        public async Task<ResGuestObj> GetGuestByGuestId(ReqByIdObj req)
        {
            ResGuestObj res = await (from g in context.Guest
                                       where g.GuestId == req.id
                                       select new ResGuestObj
                                       {
                                           GuestId = g.GuestId,
                                           FullName = g.FullName,
                                           IdNo = g.IdNo,
                                           Phone = g.Phone,
                                           Email = g.Email,
                                           Address = g.Address,
                                           ZipCode = g.ZipCode,
                                           Kecamatan = g.Kecamatan,
                                           Kelurahan = g.Kelurahan,
                                           City = g.City,
                                           IsVip = g.IsVip
                                       }).FirstOrDefaultAsync();
            return res;
        }
    }
}
