using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Office;
using AdIns.Template.Interface.TransactionObjectService;
using FluentAssertions;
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
            //Office office = await context.Office.Where(x => x.OfficeCode == req.Code).AsNoTracking().FirstOrDefaultAsync();
            //if (office == null)
            //{
            //    throw new Exception("Office Code Not found");
            //}

            //ResOfficeObj resOfficeObj = new ResOfficeObj()
            //{
            //    OfficeId = office.OfficeId,
            //    OfficeCode = office.OfficeCode,
            //    OfficeName = office.OfficeName,
            //    MainBranch = office.MainBranch,
            //    OfficeParentId = office.OfficeParentId,
            //    IsActive = office.IsActive,
            //    OfficeAddress = office.OfficeAddress,
            //    OfficePhoneNumber = office.OfficePhoneNumber,
            //    RefZipcodeId = office.RefZipcodeId
            //};

            ResOfficeObj res = await (from o in context.Office
                                join rz in context.RefZipcode on o.RefZipcodeId equals rz.RefZipcodeId
                                where o.OfficeCode == req.Code
                                select new ResOfficeObj
                                {
                                    OfficeId = o.OfficeId,
                                    OfficeCode = o.OfficeCode,
                                    OfficeName = o.OfficeName,
                                    MainBranch = o.MainBranch,
                                    OfficeParentId = o.OfficeParentId,
                                    IsActive = o.IsActive,
                                    OfficeAddress = o.OfficeAddress,
                                    OfficePhoneNumber = o.OfficePhoneNumber,
                                    RefZipcodeId = o.RefZipcodeId,
                                    Zipcode = rz.Zipcode,
                                    Kecamatan = rz.Kecamatan,
                                    Kelurahan = rz.Kelurahan,
                                    Kota = rz.Kota
                                }).FirstOrDefaultAsync();

            return res;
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

        public async Task<ResAllOfficeObj> GetOfficeByOfficeParentCode(ReqByCodeObj req)
        {
            ResAllOfficeObj res = new ResAllOfficeObj();

            res.ResAllOffice = await (from parent in context.Office
                                      join child in context.Office on parent.OfficeId equals child.OfficeParentId
                                      where parent.OfficeCode == req.Code
                                      select new ResOfficeObj
                                      {
                                          OfficeId = child.OfficeId,
                                          OfficeParentId = child.OfficeParentId,
                                          OfficeName = child.OfficeName,
                                          OfficeCode = child.OfficeCode,
                                          OfficeAddress = child.OfficeAddress
                                      }).ToListAsync();

            return res;
        }

        public async Task<ResAllOfficeObj> GetOfficeWithMainBranch(ReqByBoolObj req)
        {
            ResAllOfficeObj res = new ResAllOfficeObj();

            res.ResAllOffice = (from o in context.Office
                                where o.MainBranch == req.Bool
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
