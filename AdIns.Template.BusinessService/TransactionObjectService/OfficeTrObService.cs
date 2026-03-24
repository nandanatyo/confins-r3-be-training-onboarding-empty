using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Office;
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

        public OfficeTrObService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResOfficeObj> GetOfficeByOfficeId(ReqByIdObj req)
        {
            Office office = await context.Office.Where(x => x.OfficeId == req.Id).AsNoTracking().FirstOrDefaultAsync();
            if (office == null) {
                throw new Exception("Office ID Not found");
            }

            ResOfficeObj resOfficeObj = new ResOfficeObj()
            {
                OfficeId = office.OfficeId,
                OfficeCode = office.OfficeCode,
                OfficeName = office.OfficeName,
                MainBranch = office.MainBranch,
                OfficeParentId = office.OfficeParentId,
                IsActive = office.IsActive,
                OfficeAddress = office.OfficeAddress,
                OfficePhoneNumber = office.OfficePhoneNumber,
                RefZipcodeId = office.RefZipcodeId
            };

            return resOfficeObj;
        }

        public async Task<ResOfficeObj> GetOfficeByOfficeCode(ReqByCodeObj req)
        {
            Office office = await context.Office.Where(x => x.OfficeCode == req.Code).AsNoTracking().FirstOrDefaultAsync();
            if (office == null)
            {
                throw new Exception("Office Code Not found");
            }

            ResOfficeObj resOfficeObj = new ResOfficeObj()
            {
                OfficeId = office.OfficeId,
                OfficeCode = office.OfficeCode,
                OfficeName = office.OfficeName,
                MainBranch = office.MainBranch,
                OfficeParentId = office.OfficeParentId,
                IsActive = office.IsActive,
                OfficeAddress = office.OfficeAddress,
                OfficePhoneNumber = office.OfficePhoneNumber,
                RefZipcodeId = office.RefZipcodeId
            };

            return resOfficeObj;
        }

        public async Task<ResAllOfficeObj> GetAllOffice()
        {
            ResAllOfficeObj res = new ResAllOfficeObj();    
                
            res.ResAllOffice = (from o in context.Office
                                select new ResOfficeObj
                                {
                                    OfficeId = o.OfficeId,
                                    OfficeName = o.OfficeName,
                                    OfficeCode = o.OfficeCode,
                                    MainBranch = o.MainBranch,
                                    OfficeParentId = o.OfficeParentId,
                                    IsActive = o.IsActive,
                                    OfficeAddress = o.OfficeAddress,
                                    OfficePhoneNumber = o.OfficePhoneNumber,
                                    RefZipcodeId = o.RefZipcodeId
                                }).ToList();

            return res;
        }
    }
}
