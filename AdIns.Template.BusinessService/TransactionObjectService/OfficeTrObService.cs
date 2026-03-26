using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.request.general;
using AdIns.Template.DTO.response.employee;
using AdIns.Template.DTO.response.office;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class OfficeTrObService : BaseService, IOfficeTrObService
    {
         private readonly TemplateContext context;
          private readonly IRepository repository;

         public OfficeTrObService(
            TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository
        ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        public async Task<ResEmployeeByOfficeListObj> GetEmployeeByOfficeCode(ReqByCodeObj req)
        {
            if (string.IsNullOrEmpty(req.code))
                throw new Exception("OfficeCode wajib diisi");

            var data = await context.Employees
                .AsNoTracking()
                .Include(x => x.Office)
                .Where(x => x.Office.OfficeCode == req.code)
                .Select(x => new ResEmployeeByOfficeObj
                {
                    EmployeeCode = x.EmployeeCode,
                    EmployeeName = x.EmployeeName,
                    EmployeeAddress = x.EmployeeAddress,
                    EmployeePhoneNumber = x.EmployeePhoneNumber
                })
                .ToListAsync();

            return new ResEmployeeByOfficeListObj
            {
                EmployeeList = data
            };
        }

        public async Task<ResOfficeListObj> GetChildOfficeByParentCode(ReqByCodeObj req)
        {
            if (string.IsNullOrEmpty(req.code))
                throw new Exception("OfficeCode wajib diisi");

            var parent = await context.Offices
                .FirstOrDefaultAsync(x => x.OfficeCode == req.code);

            if (parent == null)
                throw new Exception("Office tidak ditemukan");

            var data = await context.Offices
                .AsNoTracking()
                .Where(x => x.OfficeParentId == parent.OfficeId)
                .Select(x => new ResOfficeObj
                {
                    OfficeCode = x.OfficeCode,
                    OfficeName = x.OfficeName,
                    OfficeAddress = x.OfficeAddress
                })
                .ToListAsync();

            return new ResOfficeListObj
            {
                OfficeList = data
            };
        }

        public async Task<ResOfficeListObj> GetAllParentOffice()
        {
            var data = await context.Offices
                .AsNoTracking()
                .Where(o => o.MainBranch == true) 
                .Select(o => new ResOfficeObj
                {
                    OfficeId = o.OfficeId,
                    OfficeCode = o.OfficeCode,
                    OfficeName = o.OfficeName,
                    OfficeAddress = o.OfficeAddress
                })
                .ToListAsync();

            return new ResOfficeListObj
            {
                OfficeList = data
            };
        }

        public async Task<ResOfficeDetailObj> GetOfficeDetail(ReqByCodeObj req)
        {
            if (string.IsNullOrEmpty(req.code))
                throw new Exception("OfficeCode wajib diisi");

            var data = await context.Offices
                .AsNoTracking()
                .Include(o => o.ParentOffice)
                .Include(o => o.RefZipcode)
                .Where(o => o.OfficeCode == req.code)
                .Select(o => new ResOfficeDetailObj
                {
                    OfficeCode = o.OfficeCode,
                    OfficeName = o.OfficeName,
                    MainBranch = o.MainBranch,
                    OfficeParentId = o.ParentOffice != null ? o.ParentOffice.OfficeId : 0,
                    OfficeParentCode = o.ParentOffice != null ? o.ParentOffice.OfficeCode : null,
                    OfficeParentName = o.ParentOffice != null ? o.ParentOffice.OfficeName : null,
                    OfficeAddress = o.OfficeAddress,
                    OfficePhoneNumber = o.OfficePhoneNumber,
                    RefZipcodeId = o.RefZipcodeId,

                    Zipcode = o.RefZipcode.Zipcode,
                    Kelurahan = o.RefZipcode.Kelurahan,
                    Kecamatan = o.RefZipcode.Kecamatan,
                    Kota = o.RefZipcode.Kota
                })
                .FirstOrDefaultAsync();

            if (data == null)
                throw new Exception("Office tidak ditemukan");

            return data;
        }

        public async Task<string> GenerateOfficeCode()
        {
            string todayDate = DateTime.Now.ToString("yyMMdd");
            string prefix = "OFF";

            var ms = await context.MasterSequences
                .FirstOrDefaultAsync(x => x.MasterCode == "OFF");

            int nextSeq;

            if (ms == null)
            {
                nextSeq = 1;

                ms = new MasterSequence
                {
                    MasterCode = "OFF",
                    SequenceName = prefix, 
                    SeqNo = nextSeq
                };

                await context.MasterSequences.AddAsync(ms);
            }
            else
            {
                if (ms.SequenceName != todayDate)
                {
                    ms.SequenceName = todayDate;
                    ms.SeqNo = 1;
                }

                nextSeq = ms.SeqNo;
            }

            string officeCode = $"{prefix}{todayDate}{nextSeq:D4}";

            ms.SeqNo += 1;

            await repository.SaveChangesAsync();

            return officeCode;
        }
    }
}