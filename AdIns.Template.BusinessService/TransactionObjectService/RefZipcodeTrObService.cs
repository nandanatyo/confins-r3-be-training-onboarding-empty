using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Responses.Guest;
using AdIns.Template.DTO.Responses.RefZipcode;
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

        public async Task<ResListRefZipcodeObj> GetAllZipcode()
        {
            ResListRefZipcodeObj res = new ResListRefZipcodeObj();

            res.ListZipcodeObj = (from z in context.RefZipcode
                                  select new ResRefZipcodeObj
                                  {
                                      RefZipcodeId = z.RefZipcodeId,
                                      Zipcode = z.Zipcode,
                                      Kecamatan = z.Kecamatan,
                                      Kelurahan = z.Kelurahan,
                                      City = z.City
                                  }).ToList();
            return res;
        }

        public async Task<RefZipcode> GetZipcodeById(ReqByIdObj req)
        {
            RefZipcode zipcode = await context.RefZipcode.Where(x => x.RefZipcodeId
            == req.Id).AsNoTracking().FirstOrDefaultAsync();
            return zipcode;
        }

        
    }
}
