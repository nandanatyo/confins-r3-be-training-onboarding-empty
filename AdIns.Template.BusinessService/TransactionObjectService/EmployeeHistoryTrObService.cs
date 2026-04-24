using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.EmployeeHistory;
using AdIns.Template.DTO.Response.RefFamilyRelation;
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
    public class EmployeeHistoryTrObService : BaseService, IEmployeeHistoryTrObService
    {
        private readonly TemplateContext context;

        public EmployeeHistoryTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListEmployeeHistoryObj> GetAllEmployeeHistory()
        {
            ResListEmployeeHistoryObj res = new()
            {
                ListEmployeHistory = (from e in context.EmployeeHistory
                                         select new ResEmployeeHistoryObj
                                         {
                                             EmployeeHistoryId = e.EmployeeHistoryId,
                                             EmployeeId = e.EmployeeId,
                                             EmployeeCode = e.EmployeeCode,
                                             EmployeeName = e.EmployeeName,
                                             OfficeId = (long)e.OfficeId,
                                             KtpNo = e.KtpNo,
                                             Gender = e.Gender,
                                             IsMarried = e.IsMarried,
                                             JoinDt = e.JoinDt,
                                             EmployeeAddress = e.EmployeeAddress,
                                             EmployeePhoneNumber = e.EmployeePhoneNumber,
                                             EmployeeStatus = e.EmployeeStatus,
                                             ContractStatus = e.ContractStatus,
                                             AssignedStatus = e.AssignedStatus,
                                             RefZipcodeId = e.RefZipcodeId,
                                             UpdateSeq = e.UpdateSeq,
                                         }).AsNoTracking().ToList()
            };
            return await Task.FromResult(res);
        }

        public async Task<ResListEmployeeHistoryObj> GetAllEmployeeHistoryByEmployeeCode(ReqByCodeObj req)
        {
            ResListEmployeeHistoryObj res = new()
            {
                ListEmployeHistory = (from eh in context.EmployeeHistory
                                      join e in context.Employee on eh.EmployeeId equals e.EmployeeId
                                      where e.EmployeeCode == req.Code
                                      select new ResEmployeeHistoryObj
                                      {
                                          EmployeeHistoryId = eh.EmployeeHistoryId,
                                          EmployeeId = e.EmployeeId,
                                          EmployeeCode = eh.EmployeeCode,
                                          EmployeeName = eh.EmployeeName,
                                          OfficeId = (long)eh.OfficeId,
                                          KtpNo = eh.KtpNo,
                                          Gender = eh.Gender,
                                          IsMarried = eh.IsMarried,
                                          JoinDt = eh.JoinDt,
                                          EmployeeAddress = eh.EmployeeAddress,
                                          EmployeePhoneNumber = eh.EmployeePhoneNumber,
                                          EmployeeStatus = eh.EmployeeStatus,
                                          ContractStatus = eh.ContractStatus,
                                          AssignedStatus = eh.AssignedStatus,
                                          RefZipcodeId = eh.RefZipcodeId,
                                          UpdateSeq = eh.UpdateSeq,
                                      }).AsNoTracking().ToList()
            };
            return await Task.FromResult(res);
        }

        public async Task<ResEmployeeHistoryObj> GetEmployeeHistoryByEmployeeHistoryId(ReqByIdObj req)
        {
            EmployeeHistory employeeHistory = await context.EmployeeHistory.Where(x => x.EmployeeHistoryId == req.Id)
                .AsNoTracking().SingleOrDefaultAsync();

            if (employeeHistory == null)
            {
                return null;
            }

            ResEmployeeHistoryObj res = new()
            {
                EmployeeHistoryId = employeeHistory.EmployeeHistoryId,
                EmployeeId = employeeHistory.EmployeeId,
                EmployeeCode = employeeHistory.EmployeeCode,
                EmployeeName = employeeHistory.EmployeeName,
                OfficeId = (long)employeeHistory.OfficeId,
                KtpNo = employeeHistory.KtpNo,
                Gender = employeeHistory.Gender,
                IsMarried = employeeHistory.IsMarried,
                JoinDt = employeeHistory.JoinDt,
                EmployeeAddress = employeeHistory.EmployeeAddress,
                EmployeePhoneNumber = employeeHistory.EmployeePhoneNumber,
                EmployeeStatus = employeeHistory.EmployeeStatus,
                ContractStatus = employeeHistory.ContractStatus,
                AssignedStatus = employeeHistory.AssignedStatus,
                RefZipcodeId = employeeHistory.RefZipcodeId,
                UpdateSeq = employeeHistory.UpdateSeq,
            };

            return res;
        }
    }
}
