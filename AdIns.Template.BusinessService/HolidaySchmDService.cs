using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.HolidaySchmD;
using AdIns.Template.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService
{
    public class HolidaySchmDService : BaseService, IHolidaySchmDService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        public HolidaySchmDService(TemplateContext context, IHttpContextAccessor ContextAccessor, Func<BaseDbContext, IRepository> repository) : base(ContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }
        public async Task<HolidaySchmD> GetHolidaySchmDByHolidayDT(DateTime HolidayDT)
        {
            HolidaySchmD holiday = new HolidaySchmD();
            holiday = await context.HolidaySchmD.Where(x => x.HolidayDT == HolidayDT).AsNoTracking().FirstOrDefaultAsync();

            return holiday;
        }
        public async Task<HolidaySchmD> GetHolidaySchmDForUpdateByHolidayDT(DateTime HolidayDT)
        {
            HolidaySchmD holiday = new HolidaySchmD();
            holiday = await context.HolidaySchmD.Where(x => x.HolidayDT == HolidayDT).FirstOrDefaultAsync();

            return holiday;
        }
        public async Task<ResListTotalCountHolidaySchmDObj> GetListTotalCountHolidaySchmDGroupedByHolidaySchmHId()
        {
            ResListTotalCountHolidaySchmDObj response = new ResListTotalCountHolidaySchmDObj();
            response.ListTotalHolidaySchmDs = context.HolidaySchmH
                .Select(holiday => new ListTotalHolidaySchmDObj
                {
                    HolidaySchmHId = holiday.HolidaySchmHId,
                    HolidaySchmCode = holiday.HolidaySchmCode,
                    TotalCountHolidaySchmDs = holiday.HolidaySchmDs.Count()
                }).OrderBy(holiday => holiday.HolidaySchmHId).ToList();

            return response;
        }
        public async Task<ResListHolidaySchmDObj> GetHolidaySchmDByHolidaySchmHId(long HolidaySchmHId)
        {
            ResListHolidaySchmDObj holiday = new ResListHolidaySchmDObj();
            holiday.ListHolidayDs = context.HolidaySchmD.Where(x => x.HolidaySchmHId == HolidaySchmHId).Select(x => new ListHolidaySchmDObj
            {
                HolidaySchmDId = x.HolidaySchmDId,
                HolidayDT = x.HolidayDT,
                Descr = x.Descr,
                IsPublicHoliday = x.IsPublicHoliday
            }).AsNoTracking().ToList();
            holiday.HolidaySchmHId = HolidaySchmHId;
            return holiday;
        }

        public async Task<ResListHolidaySchmDObj> GetHolidaySchmDForUpdateByHolidaySchmHId(long HolidaySchmHId)
        {
            ResListHolidaySchmDObj holiday = new ResListHolidaySchmDObj();
            holiday.ListHolidayDs = context.HolidaySchmD.Where(x => x.HolidaySchmHId == HolidaySchmHId).Select(x => new ListHolidaySchmDObj
            {
                HolidaySchmDId = x.HolidaySchmDId,
                HolidayDT = x.HolidayDT,
                Descr = x.Descr,
                IsPublicHoliday = x.IsPublicHoliday
            }).ToList();
            holiday.HolidaySchmHId = HolidaySchmHId;
            return holiday;
        }

    }
}
