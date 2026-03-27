using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Reference;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RefZipcodeTrObService : BaseService, IRefZipcodeTrObService
    {
        private readonly TemplateContext context;
        public RefZipcodeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResZipcodeDetailObj> GetZipcodeById(ReqByIdObj req)
        {
            RefZipcode zipcode = await context.RefZipcode.Where(x => x.RefZipcodeId == req.Id).AsNoTracking().FirstOrDefaultAsync();

            if (zipcode == null)
            {
                return null;
            }

            ResZipcodeDetailObj res = new ResZipcodeDetailObj
            {
                RefZipcodeId = zipcode.RefZipcodeId,
                Zipcode = zipcode.Zipcode,
                Kecamatan = zipcode.Kecamatan,
                Kelurahan = zipcode.Kelurahan,
                Kota = zipcode.Kota
            };

            return res;
        }

        public async Task<ResZipcodeDetailObj> GetZipcodeByZipcode(ReqByCodeObj req)
        {
            // Tanpa AsNoTracking sesuai standar barumu
            RefZipcode z = await context.RefZipcode
                .Where(x => x.Zipcode == req.Code).AsNoTracking()
                .FirstOrDefaultAsync();

            if (z == null) return null;

            return new ResZipcodeDetailObj
            {
                RefZipcodeId = z.RefZipcodeId,
                Zipcode = z.Zipcode,
                Kecamatan = z.Kecamatan,
                Kelurahan = z.Kelurahan,
                Kota = z.Kota
            };
        }
    }
}
