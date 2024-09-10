using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.WorkingHourSchmH;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.WorkingHourSchm;
using AdIns.Template.Interface;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch.Internal;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService
{
    public class WorkingHourSchmHService : BaseService, IWorkingHourSchmHService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IWorkingHourSchmDService iWorkingHourSchmDService;
        public WorkingHourSchmHService(TemplateContext context, IHttpContextAccessor ContextAccessor, IWorkingHourSchmDService iWorkingHourSchmDService, Func<BaseDbContext, IRepository> repository) : base(ContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iWorkingHourSchmDService = iWorkingHourSchmDService;
        }

        public async Task<WorkingHourSchmH> GetWorkingHourSchmHByWorkingHourSchmCode(string workingHourCode)
        {
            WorkingHourSchmH workingHour = new WorkingHourSchmH();
            workingHour = await context.WorkingHourSchmH.Where(x => x.WorkingHourSchmCode == workingHourCode).AsNoTracking().FirstOrDefaultAsync();

            return workingHour;
        }
        public async Task<WorkingHourSchmH> GetWorkingHourSchmHForUpdateByWorkingHourSchmCode(string workingHourCode)
        {
            WorkingHourSchmH workingHour = new WorkingHourSchmH();
            workingHour = await context.WorkingHourSchmH.Where(x => x.WorkingHourSchmCode == workingHourCode).FirstOrDefaultAsync();

            return workingHour;
        }

        public async Task<WorkingHourSchmH> GetWorkingHourById(long workingHourID)
        {
            WorkingHourSchmH workingHour = new WorkingHourSchmH();
            workingHour = await context.WorkingHourSchmH.Where(wh => wh.WorkingHourSchmHId == workingHourID).FirstOrDefaultAsync();
            return workingHour;
        }

        public async Task<ResListActiveWorkingHourSchmH> GetListActiveWorkingHourSchmH()
        {
            ResListActiveWorkingHourSchmH listActiveWorkingHourH = new ResListActiveWorkingHourSchmH();
                listActiveWorkingHourH.ListWorkingHours = 
                (from wh in context.WorkingHourSchmH
                 where wh.IsActive == true
                 select new ListWorkingHourSchmHObj
                 {
                     WorkingHourSchmHId = wh.WorkingHourSchmHId,
                     WorkingHourSchmCode = wh.WorkingHourSchmCode,
                     WorkingHourSchmName = wh.WorkingHourSchmName,
                     IsActive = wh.IsActive
                 }).ToList();

            return listActiveWorkingHourH;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> AddWorkingHourSchmH (ReqAddWorkingHourSchmHObj request)
        {
            try
            {
                WorkingHourSchmH workingHourHExist = GetWorkingHourSchmHForUpdateByWorkingHourSchmCode(request.WorkingHourSchmCode).Result;
                if (workingHourHExist == null)
                {
                    workingHourHExist = new WorkingHourSchmH()
                    {
                        WorkingHourSchmCode = request.WorkingHourSchmCode,
                        WorkingHourSchmName = request.WorkingHourSchmName,
                        IsActive = CommonConstant.DEFAULT_ACTIVE_WORKING_HOUR_SCHM
                    };

                    await repository.AddAsync(workingHourHExist);
                }
                request.ListWorkingHourSchmDs.ForEach( wd =>
                {

                    WorkingHourSchmD newWD = iWorkingHourSchmDService.GetWorkingHourSchmDByWorkingHourSchmDay(wd.WorkingHourSchmDay).Result;
                    if (newWD != null)
                    {
                        string[] err = { wd.WorkingHourSchmDay };
                        throw new AdInsCustomException(ExceptionConstant.DUPL_CODE);
                    }
                    newWD = new WorkingHourSchmD();
                    newWD.WorkingHourSchmDay = wd.WorkingHourSchmDay;
                    newWD.WorkingHourFrom1 = wd.WorkingHourFrom1;
                    newWD.WorkingHourTo1 = wd.WorkingHourTo1;
                    newWD.WorkingHourFrom2 = wd.WorkingHourFrom2;
                    newWD.WorkingHourTo2 = wd.WorkingHourTo2;
                    //TODO : error when adding this only
                    workingHourHExist.WorkingHourSchmDs.Add(newWD);


                });
                await repository.SaveChangesAsync();    
            }
            catch(Exception e)
            {
                Console.WriteLine(e.ToString());
                throw new Exception(e.ToString());
            }
            
           
            ResponseSuccessObj response = new ResponseSuccessObj();

            return response;
        }
        


        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> DeleteWorkingHourSchmH(ReqDeleteWorkingHourSchmHObj request)
        {
            WorkingHourSchmH workingHourHExist = GetWorkingHourSchmHForUpdateByWorkingHourSchmCode(request.WorkingHourSchmCode).Result;

            if (workingHourHExist == null)
            {
                string[] err = { request.WorkingHourSchmCode };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }
            List<WorkingHourSchmD> workingHourDExisted = (
                from wd in context.WorkingHourSchmD
                join wh in context.WorkingHourSchmH
                on wd.WorkingHourSchmHId equals wh.WorkingHourSchmHId
                where wh.WorkingHourSchmCode.Equals(request.WorkingHourSchmCode)
                select wd
                ).ToList();
            repository.RemoveRange(workingHourDExisted.ToList<object>());
            //workingHourDExisted.ForEach(wd => repository.Remove(wd));
            //repository.Remove(workingHourHExist);
            await repository.SaveChangesAsync();

            ResponseSuccessObj response = new ResponseSuccessObj();

            return response;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> UpdateWorkingHourSchmH(ReqUpdateWorkingHourSchmHObj request)
        {
            WorkingHourSchmH workingHourHExist = GetWorkingHourSchmHForUpdateByWorkingHourSchmCode(request.WorkingHourSchmCode).Result;

            if (workingHourHExist == null)
            {
                string[] err = { request.WorkingHourSchmCode };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            workingHourHExist.WorkingHourSchmName = request.WorkingHourSchmName;
            workingHourHExist.IsActive = request.IsActive;

            await repository.SaveChangesAsync();

            ResponseSuccessObj response = new ResponseSuccessObj();

            return response;
        }
    }
}
