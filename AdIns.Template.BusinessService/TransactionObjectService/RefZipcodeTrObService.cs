using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Response.Zipcode;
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
        public RefZipcodeTrObService(TemplateContext templateContext,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = templateContext;
        }

        public async Task<List<ResRefZipcodeObj>> GetAll()
        {
            return await context.RefZipcodes
                .Select(x => new ResRefZipcodeObj
                {
                    RefZipcodeId = x.RefZipcodeId,
                    Zipcode = x.Zipcode,
                    Kecamatan = x.Kecamatan,
                    Kelurahan = x.Kelurahan,
                    Kota = x.Kota
                })
                .ToListAsync();
        }
    }
}
