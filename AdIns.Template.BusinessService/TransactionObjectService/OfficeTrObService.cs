using AdIns.Core.Service;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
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

        public OfficeTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Office> GetOfficeByCode(ReqByCodeObj req)
        {
            Office office = context.Office.Where(x => x.OfficeCode == req.Code).FirstOrDefaultAsync().Result;
            return office;
        }

        public async Task<Office> GetOfficeByName(ReqByNameObj req)
        {
            Office office = context.Office.Where(x => x.OfficeName == req.Name).FirstOrDefaultAsync().Result;
            return office;
        }

        public async Task<ResListOfficeParentObj> GetListOfficeParent()
        {
            ResListOfficeParentObj res = new ResListOfficeParentObj();
            res.ResOfficeParentObjList = await (from o in context.Office
                                                where o.MainBranch == true
                                                select new ResOfficeParentObj
                                                {
                                                    OfficeCode = o.OfficeCode,
                                                    OfficeName = o.OfficeName
                                                }).AsNoTracking().ToListAsync();

            return res;
        }

        public async Task<ResListOfficeObj> GetListOfficeMemberByParentCode(ReqByCodeObj req)
        {
            Office office = GetOfficeByCode(new ReqByCodeObj { Code = req.Code }).Result;
            if (office == null)
            {
                throw new AdInsCustomException(ExceptionConstant.OFFICE_NOT_FOUND, req.Code);
            }
            ResListOfficeObj res = new ResListOfficeObj();
            res.ListOffice = await (from o in context.Office
                                    where o.OfficeParentId == office.OfficeId
                                    select new ResOfficeObj
                                    {
                                        OfficeCode = o.OfficeCode,
                                        OfficeName = o.OfficeName,
                                        OfficeAddress = o.OfficeAddress
                                    }).AsNoTracking().ToListAsync();

            return res;
        }

        public async Task<ResOfficeObj> GetDataOfficeByCode(ReqByCodeObj req)
        {
            ResOfficeObj res = await (from o in context.Office
                                      join rz in context.RefZipcode
                                      on o.RefZipcodeId equals rz.RefZipcodeId
                                      join op in context.Office
                                      on o.OfficeParentId equals op.OfficeId into officeGroup
                                      from op in officeGroup.DefaultIfEmpty()
                                      where o.OfficeCode == req.Code
                                      select new ResOfficeObj
                                      {
                                          OfficeCode = o.OfficeCode,
                                          OfficeName = o.OfficeName,
                                          OfficeAddress = o.OfficeAddress,
                                          MainBranch = o.MainBranch,
                                          OfficeParentCode = op != null ? op.OfficeCode : null,
                                          OfficePhoneNumber = o.OfficePhoneNumber,
                                          RefZipcodeId = o.RefZipcodeId,
                                          Zipcode = rz.Zipcode,
                                          Kecamatan = rz.Kecamatan,
                                          Kelurahan = rz.Kelurahan,
                                          Kota = rz.Kota,
                                      }).AsNoTracking().FirstOrDefaultAsync();

            return res;
        }
    }
}
