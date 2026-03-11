using AdIns.Core.Service;
using AdIns.Foundation.DTO.Response.CustAddr;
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

        public GuestTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAssesor) : base(iHttpContextAssesor)
        {
            this.context = context;
        }

        public async Task<ResAllGuestDataObj> GetGuestByGuestId(ReqByIdObj req)
        {

            var guestData = await (from g in context.Guests
                                   where g.GuestId == req.Id
                                      select new ResAllGuestDataObj

                                      {

                                          GuestId = g.GuestId,

                                          FullName = g.FullName,

                                          IdNo = g.IdNo,

                                          Email = g.Email,

                                          Phone = g.Phone,

                                          IsVip = g.IsVip,

                                          Address = g.Address,

                                          ZipCode = g.ZipCode,

                                          Kecamatan = g.Kecamatan,

                                          Kelurahan = g.Kelurahan,

                                          City = g.City,

                                      }).AsNoTracking().FirstOrDefaultAsync();

            return guestData;

        }

        public async Task<Guest> GetGuestByGuestIdNo(ReqByNoObj req)
        {
            Guest guest = await context.Guests.Where(g => g.IdNo == req.No).FirstOrDefaultAsync();
            return guest;
        }

    }
}
