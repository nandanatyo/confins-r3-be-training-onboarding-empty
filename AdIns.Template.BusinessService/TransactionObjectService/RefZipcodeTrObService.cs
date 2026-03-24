using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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
    public class RefZipcodeTrObService: BaseService, IRefZipcodeTrObService
    {
        private readonly TemplateContext context;

        public RefZipcodeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<RefZipcode> GetRefZipcodeById(ReqByIdObj req)
        {
            RefZipcode refZipcode = context.RefZipcode.Where(x=> x.RefZipcodeId == req.Id).FirstOrDefaultAsync().Result;
            return refZipcode;
        }

        public async Task<ResListRefZipcodeObj> GetAllRefZipcodes()
        {
            ResListRefZipcodeObj res = new ResListRefZipcodeObj();
            res.RefZipcodes = await (from rz in context.RefZipcode
                                     select new ResRefZipcodeObj
                                     {
                                         RefZipcodeId = rz.RefZipcodeId,
                                         Zipcode = rz.Zipcode,
                                         Kecamatan = rz.Kecamatan,
                                         Kelurahan = rz.Kelurahan,
                                         Kota = rz.Kota,
                                         IsActive = rz.IsActive
                                     }).AsNoTracking().ToListAsync();

            return res;
        }
    }
}
