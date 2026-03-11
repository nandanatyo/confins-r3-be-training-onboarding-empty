using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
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

        public GuestTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<Guest> GetGuestById(ReqByIdObj request)
        {
            Guest guest = await context.Guest.Where(x => x.GuestId == request.Id).FirstOrDefaultAsync();
            return guest ?? null;
        }

        public async Task<Guest> GetGuestByIdNo(ReqByNumberObj request)
        {
            Guest guest = await context.Guest.Where(x => x.IdNo == request.Number).FirstOrDefaultAsync();
            return guest ?? null;
        }

        public async Task<ResGuestObj> GetGuestByIdNoMapped(ReqByNumberObj request)
        {
            ResGuestObj res = await (from g in context.Guest join rz in context.RefZipCode on g.ZipCode equals rz.Zipcode
                                     where g.IdNo == request.Number
                                     select new ResGuestObj
                                     {
                                         FullName = g.FullName,
                                         Email = g.Email,
                                         IdNo = g.IdNo,
                                         Phone = g.Phone,
                                         IsVip = g.IsVip,
                                         Address = g.Address,
                                         Zipcode = g.ZipCode,
                                         RefZipcodeId = rz.RefZipCodeId,
                                         Kecamatan = rz.Kecamatan,
                                         Kelurahan = rz.Kelurahan,
                                         City = rz.City
                                     }).FirstOrDefaultAsync();
            return res ?? null;
        }
    }
}
