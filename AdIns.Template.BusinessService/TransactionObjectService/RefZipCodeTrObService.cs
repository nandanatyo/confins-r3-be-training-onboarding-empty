using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.RefZipCode;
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

        public RefZipCodeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAssesor) : base(iHttpContextAssesor)
        {
            this.context = context;
        }

        public async Task<ResListRefZipCodeObj> GetAllRefZipCode()
        {
            ResListRefZipCodeObj res = new ResListRefZipCodeObj();

            res.ListZipCode = (from z in context.RefZipcodes
                               select new ResRefZipCodeObj
                               {
                                   RefZipCodeId = z.RefZipcodeId,
                                   ZipCode = z.Zipcode,
                                   Kecamatan = z.Kecamatan,
                                   Kelurahan = z.Kelurahan,
                                   City = z.City
                               }).ToList();
                               
                return res;
        }
    }
}
