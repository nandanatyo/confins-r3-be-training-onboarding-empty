using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.RefTaxScheme;
using AdIns.Template.DTO.Response.RefZipcode;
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
    public class RefZipcodeTrObService : BaseService, IRefZipcodeTrObService
    {
        private readonly TemplateContext context;

        public RefZipcodeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListRefZipcodeObj> GetAllRefZipcode()
        {
            ResListRefZipcodeObj res = new()
            {
                ListRefZipcode = (from r in context.RefZipcode
                                    select new RefZipcodeObj
                                    {
                                        RefZipcodeId = r.RefZipcodeId,
                                        Zipcode = r.Zipcode,
                                        Kecamatan = r.Kecamatan,
                                        Keluarahan = r.Kelurahan,
                                        Kota = r.Kota,
                                        IsActive = r.IsActive,
                                    }).AsNoTracking().ToList()
            };

            return await Task.FromResult(res);
        }

        public async Task<ResRefZipcodeObj> GetRefZipcodeByRefZipcodeId(ReqByIdObj req)
        {
            RefZipcode refZipcode = await context.RefZipcode.Where(x => x.RefZipcodeId == req.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (refZipcode == null)
            {
                return null;
            }

            ResRefZipcodeObj res = new()
            {
                RefZipcodeId = refZipcode.RefZipcodeId,
                Zipcode = refZipcode.Zipcode,
                Kecamatan = refZipcode.Kecamatan,
                Keluarahan = refZipcode.Kelurahan,
                IsActive = refZipcode.IsActive,
            };

            return res;
        }

        public async Task<ResRefZipcodeObj> GetRefZipcodeByZipcode(ReqByCodeObj req)
        {
            RefZipcode refZipcode = await context.RefZipcode.Where(x => x.Zipcode == req.Code)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (refZipcode == null)
            {
                return null;
            }

            ResRefZipcodeObj res = new()
            {
                RefZipcodeId = refZipcode.RefZipcodeId,
                Zipcode = refZipcode.Zipcode,
                Kecamatan = refZipcode.Kecamatan,
                Keluarahan = refZipcode.Kelurahan,
                IsActive = refZipcode.IsActive,
            };

            return res;
        }
    }
}
