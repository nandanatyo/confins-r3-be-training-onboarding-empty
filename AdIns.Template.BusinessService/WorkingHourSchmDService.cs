using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.HolidaySchmD;
using AdIns.Template.DTO.Response.WorkingHourSchm;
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
    public class WorkingHourSchmDService : BaseService , IWorkingHourSchmDService

    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        public WorkingHourSchmDService(TemplateContext context, IHttpContextAccessor ContextAccessor, Func<BaseDbContext, IRepository> repository) : base(ContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        public async Task<WorkingHourSchmD> GetWorkingHourSchmDByWorkingHourSchmDay(string WorkingHourSchmDay)
        {
            WorkingHourSchmD workingHour = new WorkingHourSchmD();
            workingHour = await context.WorkingHourSchmD.Where(x => x.WorkingHourSchmDay == WorkingHourSchmDay).AsNoTracking().FirstOrDefaultAsync();

            return workingHour;
        }
        public async Task<WorkingHourSchmD> GetWorkingHourSchmDByWorkingHourSchmHId(long workingHourSchmHId)
        {
            WorkingHourSchmD workingHour = new WorkingHourSchmD();
            workingHour = await context.WorkingHourSchmD.Where(x => x.WorkingHourSchmHId == workingHourSchmHId).AsNoTracking().FirstOrDefaultAsync();

            return workingHour;
        }
        public async Task<WorkingHourSchmD> GetWorkingHourSchmDForUpdateByWorkingHourSchmHId(long workingHourSchmHId)
        {
            WorkingHourSchmD workingHour = new WorkingHourSchmD();
            workingHour = await context.WorkingHourSchmD.Where(x => x.WorkingHourSchmHId == workingHourSchmHId).FirstOrDefaultAsync();

            return workingHour;
        }

        public async Task<ResListWorkingHourSchmD> GetListWorkingHourSchmDByWorkingHourSchmHId(long workingHourSchmHId)
        {
            ResListWorkingHourSchmD listWorkingHourDs = new ResListWorkingHourSchmD();
            listWorkingHourDs.listWorkingHourSchmDs = (from  wd in context.WorkingHourSchmD
                                 where wd.WorkingHourSchmHId == workingHourSchmHId
                                 select new ListWorkingHourSchmDObj
                                 {
                                     WorkingHourSchmDay = wd.WorkingHourSchmDay,
                                     WorkingHourFrom1 = wd.WorkingHourFrom1,
                                     WorkingHourTo1 = wd.WorkingHourTo1,
                                     WorkingHourFrom2 = wd.WorkingHourFrom2,
                                     WorkingHourTo2 = wd.WorkingHourTo2
                                 }
                                 ).ToList();
            listWorkingHourDs.WorkingHourSchmHId = workingHourSchmHId;

            return listWorkingHourDs;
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
    }
}
