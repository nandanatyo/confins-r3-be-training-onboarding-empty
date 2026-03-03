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

        public async Task<ResGuestObj> GetGuestById(ReqByIdObj req)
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
            Guest guest = context.Guest.Where(x => x.IdNo == req.No).AsNoTracking().FirstOrDefaultAsync().Result;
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
    }
}
