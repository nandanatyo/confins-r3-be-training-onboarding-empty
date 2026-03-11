using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Response.RefZipCode;
using AdIns.Template.DTO.Response.Room;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RefZipCodeTrObService : BaseService, IRefZipCodeTrObService
    {
        private readonly TemplateContext context;
        public RefZipCodeTrObService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }
        public async Task<ResListRefZipCodeObj> GetAllZipCode()
        {
            ResListRefZipCodeObj res = new ResListRefZipCodeObj();
            res.ListZipCode = (from r in context.RefZipCode
                               select new ResRefZipCodeObj
                               {
                                   RefZipCodeId = r.RefZipCodeId,
                                   ZipCode = r.ZipCode,
                                   Kecamatan = r.Kecamatan,
                                   Kelurahan = r.Kelurahan,
                                   City = r.City,
                               }
                               ).ToList();
            return res;
        }
    }
}
