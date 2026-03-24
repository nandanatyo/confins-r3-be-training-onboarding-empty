using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.request.general;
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
    public class OfficeTrObService : BaseService, IOfficeTrObService
    {
        private readonly TemplateContext context;
        public OfficeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Office> GetOfficeByOfficeId(ReqByIdObj req)
        {
            // Membandingkan officeid yang ada didatabase dengan yang direquest
            Office office = await context.Office.Where(x => x.OfficeId == req.id).FirstOrDefaultAsync();
            // Mengembalikan hasilnya
            return office;
        }

        public async Task<Office> GetOfficeByOfficeCode(ReqByCodeObj req)
        {
            // Membandingkan office code yang ada didatabase dengan yang direquest
            Office office = await context.Office.Where(x => x.OfficeCode == req.code).FirstOrDefaultAsync();
            // Mengembalikan hasilnya
            return office;
        }
    }
}
