using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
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

        public RefZipcodeTrObService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResAllZipcodeObj> GetAllZipcode()
        {
            ResAllZipcodeObj res = new ResAllZipcodeObj();
            res.ZipcodeObjList = await (
                from z in context.RefZipcode
                select new ResZipcodeObj
                {
                    RefZipcodeId = z.RefZipcodeId,
                    Zipcode = z.Zipcode,
                    Kecamatan = z.Kecamatan,
                    Kelurahan = z.Kelurahan,
                    Kota=z.Kota
                }).ToListAsync();

            return res;
        }
    }
}
