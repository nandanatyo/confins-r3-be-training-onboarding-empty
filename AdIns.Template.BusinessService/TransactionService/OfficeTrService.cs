using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.License.Models;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OfficeTrService : BaseService, IOfficeTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IOfficeTrObService iOfficeTrObService;
        private readonly IRefZipcodeTrObService iRefZipcodeTrObService;
        private readonly IEmployeeTrObService iEmployeeTrObService;

        public OfficeTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IOfficeTrObService iOfficeTrObService, IRefZipcodeTrObService iRefZipcodeTrObService, IEmployeeTrObService iEmployeeTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iOfficeTrObService = iOfficeTrObService;
            this.iRefZipcodeTrObService = iRefZipcodeTrObService;
            this.iEmployeeTrObService = iEmployeeTrObService;
        }

        [Decorate(typeof(TransactionHandler))]

        public async Task<Office> AddOffice(ReqAddOfficeObj req)
        {
            //Office currentOffice = await iOfficeTrObService.GetOfficeByName(new ReqByNameObj { Name = req.OfficeName });
            //if (currentOffice != null)
            //{
            //    throw new AdInsCustomException(ExceptionConstant.DUPL_OFFICE_NAME, req.OfficeName);
            //}

            RefZipcode refZipcode = await iRefZipcodeTrObService.GetRefZipcodeById(new ReqByIdObj { Id = req.RefZipcodeId });
            if (refZipcode == null)
            {
                throw new AdInsCustomException(ExceptionConstant.REF_ZIPCODE_NOT_FOUND);
            }

            if (!req.MainBranch && req.OfficeParentCode == null)
            {
                throw new AdInsCustomException(ExceptionConstant.OFFICE_PARENT_NOT_SELECTED);
            }

            Office newOffice = new Office()
            {
                OfficeName = req.OfficeName,
                OfficeCode = await GenerateOfficeCode(),
                MainBranch = req.MainBranch,
                IsActive = true,
                OfficeAddress = req.OfficeAddress,
                OfficePhoneNumber = req.OfficePhoneNumber,
                RefZipcodeId = refZipcode.RefZipcodeId

            };

            if (!string.IsNullOrWhiteSpace(req.OfficeParentCode))
            {
                Office officeParent = await iOfficeTrObService.GetOfficeByCode(new ReqByCodeObj { Code = req.OfficeParentCode });
                if (officeParent == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.OFFICE_PARENT_NOT_FOUND);
                }
                newOffice.OfficeParentId = officeParent.OfficeId;
            }

            if (req.OfficeEmployees != null && req.OfficeEmployees.Any())
            {
                var codes = req.OfficeEmployees.Select(x => x.EmployeeCode).ToList();

                var employees = await context.Employee.Where(x => codes.Contains(x.EmployeeCode)).ToListAsync();

                bool allIntern = employees.All(x => x.ContractStatus == "Intern");

                if (allIntern)
                {
                    throw new AdInsCustomException(
                        ExceptionConstant.INVALID_OFFICE_COMPOSITION
                    );
                }

            }

            try
            {
                await repository.AddAsync(newOffice);
                await repository.SaveChangesAsync();

                if (req.OfficeEmployees != null && req.OfficeEmployees.Any())
                {
                    foreach (var item in req.OfficeEmployees)
                    {
                        Employee employee = await iEmployeeTrObService.GetEmployeeByCode(new ReqByCodeObj { Code = item.EmployeeCode });
                        if (employee == null)
                        {
                            throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_NOT_FOUND);
                        }
                        if (employee.OfficeId != null)
                        {
                            throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_ASSIGNED);
                        }
                        employee.OfficeId = newOffice.OfficeId;
                        employee.AssignedStatus = CommonConstant.ASSIGNED_STATUS_ASSIGNED;

                        var updateSeq = await context.EmployeeHistory
                            .Where(x => x.EmployeeId == employee.EmployeeId)
                            .OrderByDescending(x => x.UpdateSeq)
                            .Select(x => x.UpdateSeq)
                            .FirstOrDefaultAsync();

                        EmployeeHistory newEmployeeHistory = new EmployeeHistory()
                        {
                            EmployeeName = employee.EmployeeName,
                            EmployeeCode = employee.EmployeeCode,
                            KtpNo = employee.KtpNo,
                            Gender = employee.Gender,
                            IsMarried = employee.IsMarried,
                            JoinDt = employee.JoinDt,
                            EmployeeAddress = employee.EmployeeAddress,
                            EmployeePhoneNumber = employee.EmployeePhoneNumber,
                            EmployeeStatus = employee.EmployeeStatus,
                            AssignedStatus = employee.AssignedStatus,
                            RefZipcodeId = employee.RefZipcodeId,
                            OfficeId = newOffice.OfficeId,
                            ContractStatus = employee.ContractStatus,
                            UpdateSeq = updateSeq + 1
                        };

                        employee.EmployeeHistories.Add(newEmployeeHistory);
                    }
                }

                await repository.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }

            return newOffice;
        }
        public async Task<Office> UpdOffice(ReqUpdOfficeObj req)
        {
            Office currentOffice = await iOfficeTrObService.GetOfficeByCode(new ReqByCodeObj { Code = req.OfficeCode });
            if (currentOffice == null)
            {
                throw new AdInsCustomException(ExceptionConstant.OFFICE_NOT_FOUND, req.OfficeCode);
            }

            RefZipcode refZipcode = await iRefZipcodeTrObService.GetRefZipcodeById(new ReqByIdObj { Id = req.RefZipcodeId });
            if (refZipcode == null)
            {
                throw new AdInsCustomException(ExceptionConstant.REF_ZIPCODE_NOT_FOUND);
            }

            currentOffice.OfficeName = req.OfficeName;
            currentOffice.MainBranch = req.MainBranch;
            currentOffice.OfficeAddress = req.OfficeAddress;
            currentOffice.OfficePhoneNumber = req.OfficePhoneNumber;
            currentOffice.RefZipcodeId = refZipcode.RefZipcodeId;
            currentOffice.OfficeParentId = null;

            if (!string.IsNullOrWhiteSpace(req.OfficeParentCode) && !req.MainBranch)
            {
                Office officeParent = await iOfficeTrObService.GetOfficeByCode(new ReqByCodeObj { Code = req.OfficeParentCode });
                if (officeParent == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.OFFICE_PARENT_NOT_FOUND);
                }
                currentOffice.OfficeParentId = officeParent.OfficeId;
            }

            var currentEmployees = context.Employee.Where(x => x.OfficeId == currentOffice.OfficeId).ToList();

            foreach (var employee in currentEmployees)
            {
                employee.OfficeId = null;
                employee.AssignedStatus = CommonConstant.ASSIGNED_STATUS_UNASSIGNED;
            }

            if (req.OfficeEmployees != null && req.OfficeEmployees.Any())
            {
                var codes = req.OfficeEmployees.Select(x => x.EmployeeCode).ToList();

                var employees = await context.Employee.Where(x => codes.Contains(x.EmployeeCode)).ToListAsync();
                bool allIntern = employees.All(x => x.ContractStatus == "Intern");

                if (allIntern)
                {
                    throw new AdInsCustomException(
                        ExceptionConstant.INVALID_OFFICE_COMPOSITION
                    );
                }

                foreach (var item in req.OfficeEmployees)
                {
                    var employee = await iEmployeeTrObService.GetEmployeeByCode(new ReqByCodeObj { Code = item.EmployeeCode });
                    if (employee == null)
                    {
                        throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_NOT_FOUND);
                    }
                    if (employee.OfficeId != null && employee.OfficeId != currentOffice.OfficeId)
                    {
                        throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_ASSIGNED);
                    }
                    employee.OfficeId = currentOffice.OfficeId;
                    employee.AssignedStatus = CommonConstant.ASSIGNED_STATUS_ASSIGNED;

                    var updateSeq = await context.EmployeeHistory
                        .Where(x => x.EmployeeId == employee.EmployeeId)
                        .OrderByDescending(x => x.UpdateSeq)
                        .Select(x => x.UpdateSeq)
                        .FirstOrDefaultAsync();

                    EmployeeHistory newEmployeeHistory = new EmployeeHistory()
                    {
                        EmployeeName = employee.EmployeeName,
                        EmployeeCode = employee.EmployeeCode,
                        KtpNo = employee.KtpNo,
                        Gender = employee.Gender,
                        IsMarried = employee.IsMarried,
                        JoinDt = employee.JoinDt,
                        EmployeeAddress = employee.EmployeeAddress,
                        EmployeePhoneNumber = employee.EmployeePhoneNumber,
                        EmployeeStatus = employee.EmployeeStatus,
                        AssignedStatus = employee.AssignedStatus,
                        RefZipcodeId = employee.RefZipcodeId,
                        OfficeId = employee.OfficeId ?? 0,
                        ContractStatus = employee.ContractStatus,
                        UpdateSeq = updateSeq + 1
                    };

                    employee.EmployeeHistories.Add(newEmployeeHistory);
                }

            }

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }

            return currentOffice;
        }

        public async Task<string> GenerateOfficeCode()
        {
            string TodayDate = DateTime.Now.ToString("yyMMdd");
            string orderPrefix = "OFF";

            MasterSequence ms = await context.MasterSequence.Where(x => x.MasterSeqCode == orderPrefix).FirstOrDefaultAsync();

            int nextSequenceNo;
            if (ms == null)
            {
                nextSequenceNo = 1;
                ms = new MasterSequence
                {
                    SequenceName = orderPrefix,
                    SequenceNo = nextSequenceNo,
                    MasterSeqCode = orderPrefix
                };
                await context.AddAsync(ms);
            }
            else
            {
                nextSequenceNo = ms.SequenceNo;
            }

            string orderNo = $"{orderPrefix}{TodayDate}{nextSequenceNo:D4}";
            ms.SequenceNo = nextSequenceNo + 1;
            await repository.SaveChangesAsync();
            return orderNo;
        }
    }
}
