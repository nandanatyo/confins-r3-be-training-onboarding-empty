using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.HolidaySchmD;
using AdIns.Template.DTO.Request.HolidaySchmH;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.HolidaySchmD;
using AdIns.Template.DTO.Response.HolidaySchmH;
using AdIns.Template.Interface;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService
{
    public class HolidaySchmHService : BaseService,IHolidaySchmHService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IHolidaySchmDService iHolidaySchmD;
        public HolidaySchmHService(TemplateContext context, IHttpContextAccessor ContextAccessor, IHolidaySchmDService iHolidaySchmD, Func<BaseDbContext, IRepository> repository) : base(ContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iHolidaySchmD = iHolidaySchmD;
        }

        public async Task<HolidaySchmH> GetHolidaySchmHByHolidaySchmCode(string holidayCode)
        {
            HolidaySchmH holiday = new HolidaySchmH();
            holiday = await context.HolidaySchmH.Where(x => x.HolidaySchmCode.Equals(holidayCode)).AsNoTracking().FirstOrDefaultAsync();


            return holiday;
        }
        public async Task<HolidaySchmH> GetHolidaySchmHForUpdateByHolidaySchmCode(string holidayCode)
        {
            HolidaySchmH holiday = new HolidaySchmH();
            holiday = await context.HolidaySchmH.Where(x => x.HolidaySchmCode == holidayCode).FirstOrDefaultAsync();

            return holiday;
        }

        public async Task<ResListHolidaySchmHWithoutDetailsObj> GetListActiveHolidaySchmH()
        {
            ResListHolidaySchmHWithoutDetailsObj response = new ResListHolidaySchmHWithoutDetailsObj();
            response.ListActiveHolidays = context.HolidaySchmH
                                          .Where(holiday => holiday.IsActive)
                                          .Select(holiday => new ListHolidaySchmHWithoutDetailsObj
                                          {
                                              HolidaySchmHId = holiday.HolidaySchmHId,
                                              HolidaySchmCode = holiday.HolidaySchmCode,
                                              HolidaySchmName = holiday.HolidaySchmName,
                                              IsActive = holiday.IsActive
                                          }).ToList();
            return response;
        }
        public async Task<ResListHolidaySchmHWithoutDetailsObj> GetListEmptyHolidaySchmH()
        {
            ResListHolidaySchmHWithoutDetailsObj response = new ResListHolidaySchmHWithoutDetailsObj();
            response.ListActiveHolidays = context.HolidaySchmH
                                          .Where(holiday => holiday.HolidaySchmDs.Count() == 0)
                                          .Select(holiday => new ListHolidaySchmHWithoutDetailsObj
                                          { 
                                              HolidaySchmHId = holiday.HolidaySchmHId,
                                              HolidaySchmCode = holiday.HolidaySchmCode,
                                              HolidaySchmName = holiday.HolidaySchmName,
                                              IsActive = holiday.IsActive
                                          }).ToList();
            return response;
        }

        public async Task<ResListHolidaySchmDObj> GetListHolidaySchmDWithinRangeByHolidaySchmHId(ReqGetListRangeOfHolidaySchmD request)
        {
            ResListHolidaySchmDObj response = new ResListHolidaySchmDObj();
            response.ListHolidayDs = (from hh in context.HolidaySchmH
                                      join hd in context.HolidaySchmD
                                      on hh.HolidaySchmHId equals hd.HolidaySchmHId
                                      where hh.HolidaySchmHId.Equals(request.HolidaySchmHId) && (hd.HolidayDT >= request.StartRangeDateTime && hd.HolidayDT <= request.EndRangeDateTime)
                                      select new ListHolidaySchmDObj
                                      {
                                          HolidaySchmDId = hd.HolidaySchmDId,
                                          HolidayDT = hd.HolidayDT,
                                          Descr = hd.Descr,
                                          IsPublicHoliday = hd.IsPublicHoliday
                                      }
                                      ).ToList();
            response.HolidaySchmHId = request.HolidaySchmHId;

            return response;
        }

        

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> AddHolidaySchmH(ReqAddHolidaySchmHObj request)
        {
            try
            {
                // If exist, then only add the details
                HolidaySchmH holidayH = GetHolidaySchmHForUpdateByHolidaySchmCode(request.HolidaySchmCode).Result;
                if(holidayH == null)
                {
                    holidayH = new HolidaySchmH()
                    {
                        HolidaySchmCode = request.HolidaySchmCode,
                        HolidaySchmName = request.HolidaySchmName,
                        IsActive = CommonConstant.DEFAULT_HOLIDAY_SCHM
                    };
                   await repository.AddAsync(holidayH);
                }

                request.ListHolidayDs.ForEach(async hd =>
                {
                    HolidaySchmD newHD = new HolidaySchmD()
                    {
                        HolidayDT = hd.HolidayDT,
                        IsPublicHoliday = hd.IsPublicHoliday,
                        Descr = hd.Descr
                    };
                    holidayH.HolidaySchmDs.Add(newHD);
                });
                await repository.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                throw new Exception(ex.ToString());
            }
            ResponseSuccessObj response = new ResponseSuccessObj();

            return response;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> AddRangeHolidaySchmH(ReqAddRangeHolidaySchmHObj request)
        {
            List<HolidaySchmH> listHolidays = new List<HolidaySchmH>();
            request.ListHolidayHs.ForEach(holiday =>
            {
                HolidaySchmH holidayH = GetHolidaySchmHByHolidaySchmCode(holiday.HolidaySchmCode).Result;

                if (holidayH != null)
                {
                    string[] err = { holiday.HolidaySchmCode };
                    throw new AdInsCustomException(ExceptionConstant.DUPL_CODE);
                }

                HolidaySchmH newHH = new HolidaySchmH()
                {
                    HolidaySchmCode = holiday.HolidaySchmCode,
                    HolidaySchmName = holiday.HolidaySchmName,
                    IsActive = CommonConstant.DEFAULT_HOLIDAY_SCHM
                };
                listHolidays.Add(newHH);
            });

            await repository.AddRangeAsync(listHolidays.ToList<object>());
            await repository.SaveChangesAsync();

            ResponseSuccessObj response = new ResponseSuccessObj();

            return response;
        }


        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> UpdateHolidaySchmH(ReqUpdateHolidaySchmHobj request)
        {
            HolidaySchmH holidayExist = GetHolidaySchmHForUpdateByHolidaySchmCode(request.HolidaySchmCode).Result;

            if(holidayExist == null)
            {
                string[] err = { request.HolidaySchmCode };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }
            holidayExist.HolidaySchmName = request.HolidaySchmName;
            holidayExist.IsActive = request.IsActive;
            await repository.SaveChangesAsync();

            ResponseSuccessObj response = new ResponseSuccessObj();

            return response;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> DeleteHolidaySchmH(ReqDeleteHolidaySchmHObj request)
        {
            try
            {
                HolidaySchmH holidayExist = GetHolidaySchmHForUpdateByHolidaySchmCode(request.HolidaySchmCode).Result;

                if (holidayExist == null)
                {
                    string[] err = { request.HolidaySchmCode };
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
                }

                repository.RemoveRange(holidayExist.HolidaySchmDs.ToList<object>());
                repository.Remove(holidayExist);
                await repository.SaveChangesAsync();
            }catch(Exception ex)
            {
                throw new Exception(ex.ToString());
            }

            ResponseSuccessObj response = new ResponseSuccessObj();

            return response;
        }
        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> DeleteRangeHolidaySchmH(ReqDeleteRangeHolidaySchmHObj request)
        {
            request.ListHolidayCodes.ForEach(code =>
            {
                try
                {
                    HolidaySchmH holidayExist = GetHolidaySchmHForUpdateByHolidaySchmCode(code.HolidaySchmCode).Result;

                    if (holidayExist == null)
                    {
                        string[] err = { code.HolidaySchmCode };
                        throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
                    }
                    
                    repository.RemoveRange(holidayExist.HolidaySchmDs.ToList<object>());
                    
                    repository.Remove(holidayExist);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.ToString());
                }
            });

            await repository.SaveChangesAsync();
            ResponseSuccessObj response = new ResponseSuccessObj();

            return response;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> DeleteNonPublicHolidayExistHolidaySchmH()
        {

            List<HolidaySchmH> listHolidayH = context.HolidaySchmH.ToList();
            List<HolidaySchmH> toDelete = new List<HolidaySchmH>();
            listHolidayH.ForEach(holiday =>
            {
                if(holiday.HolidaySchmDs.Count() > 0)
                {
                    int total = holiday.HolidaySchmDs.Where(d => d.IsPublicHoliday == true).Count();
                    if(total > 0) throw new AdInsCustomException(ExceptionConstant.CAN_NOT_DELETE);
                    else {
                        repository.RemoveRange(holiday.HolidaySchmDs.ToList<object>());
                        toDelete.Add(holiday);
                    }
                } else toDelete.Add(holiday);
            });
            repository.RemoveRange(toDelete.ToList<object>());
            await repository.SaveChangesAsync();
            ResponseSuccessObj response = new ResponseSuccessObj();

            return response;
        }
    }
}
