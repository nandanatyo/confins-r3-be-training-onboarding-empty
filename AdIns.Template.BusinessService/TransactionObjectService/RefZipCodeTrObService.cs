using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Res.RefZipCode;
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
    public class RefZipCodeTrObService : BaseService, IRefZipCodeTrObservice
    {
        private readonly TemplateContext context;

        public RefZipCodeTrObService(TemplateContext context, IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListRefZipcodeObj> GetAllRefZipCodes()
        {
            ResListRefZipcodeObj res = new ResListRefZipcodeObj();
            res.RefZipcodes = await (from rz in context.RefZipCode
                                     select new ResRefZipCodeObj
                                     {
                                         RefZipCodeId = rz.RefZipCodeId,
                                         ZipCode = rz.ZipCode,
                                         Kecamatan = rz.Kecamatan,
                                         Kelurahan = rz.Kelurahan,
                                         Kota = rz.Kota,
                                         IsActive = rz.IsActive
                                     }).AsNoTracking().ToListAsync();
            return res;
        }
    }
}
