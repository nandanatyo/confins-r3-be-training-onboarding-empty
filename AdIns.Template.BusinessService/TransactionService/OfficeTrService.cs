using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.Office;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OfficeTrService : BaseService, IOfficeTrService
    {
        private readonly IRepository repository;
        private readonly TemplateContext context;

        public OfficeTrService(
            TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository
        ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResOfficeObj> AddOfficeAndEmployee(ReqAddOfficeAndEmployeeObj req)
        {
            Office newOffice = new Office()
            {
                OfficeCode = await GenerateOfficeCode(),
                OfficeName = req.OfficeName,
                OfficeAddress = req.OfficeAddress,
                MainBranch = req.MainBranch,
                IsActive = req.IsActive,
                OfficeParentId = req.OfficeParentId,
                OfficePhoneNumber = req.OfficePhoneNumber,
                RefZipcodeId = req.RefZipcodeId
            };

            

            List<long> employeeIds = req.ListEmployeeObj?.Select(x => x.EmployeeId).ToList()
                 ?? new List<long>();

            if (employeeIds.Count == 0)
                //throw new Exception("Employee list is empty");
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] {"Employee List"});

            List<Employee> employees = await context.Employee
                .Where(x => employeeIds.Contains(x.EmployeeId))
                .AsTracking()
                .ToListAsync();

            if (employees.Count > 0 && employees.All(x => x.ContractStatus == "Intern"))
            {
                //throw new Exception("Office cannot be filled with only interns");
                throw new AdInsCustomException(ExceptionConstant.INTERN_ERROR);
            }

            foreach (Employee e in employees)
            {
                if (e.EmployeeStatus != "Active")
                    //throw new Exception($"The employee {e.EmployeeId} is inactive");
                    throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_INACTIVE, new[] {$"{e.EmployeeId}"});

                if (e.AssignedStatus != "Unassigned")
                    //throw new Exception($"The employee {e.EmployeeCode} has already been assigned");
                    throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_ASSIGNED, new[] {$"{e.EmployeeCode}"});

                if (e.OfficeId != null)
                    //throw new Exception($"The employee {e.EmployeeCode} has already been assigned to another office");
                    throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_ASSIGNED, new[] { $"{e.EmployeeCode}" });


                e.OfficeId = newOffice.OfficeId;
                e.AssignedStatus = "Assigned";

                context.Entry(e).State = EntityState.Modified;
            }

            await repository.AddAsync(newOffice);
            await repository.SaveChangesAsync();

            return new ResOfficeObj
            {
                OfficeId = newOffice.OfficeId,
                OfficeCode = newOffice.OfficeCode,
                OfficeName = newOffice.OfficeName,
                OfficeAddress = newOffice.OfficeAddress,
                MainBranch = newOffice.MainBranch,
                IsActive = newOffice.IsActive,
                OfficeParentId = newOffice.OfficeParentId,
                OfficePhoneNumber = newOffice.OfficePhoneNumber,
                RefZipcodeId = newOffice.RefZipcodeId,
                Employees = employees.Select(e => new ResEmployeeObj
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName
                }).ToList()
            };

        }

        public async Task<string> GenerateOfficeCode()
        {
            string prefix = "OFF";
            string datePart = DateTime.Now.ToString("yyMMdd");
            string sequenceName = $"{prefix}{datePart}";

            MasterSequence seq = await context.MasterSequence
                .FirstOrDefaultAsync(x => x.SequenceName == sequenceName);

            if (seq == null)
            {
                seq = new MasterSequence
                {
                    MasterSeqCode = prefix,
                    SequenceName = sequenceName,
                    SeqNo = 1
                };

                await repository.AddAsync(seq);
            }
            else
            {
                seq.SeqNo += 1;
            }

            await repository.SaveChangesAsync();

            string runningNumber = seq.SeqNo.ToString("D4");
            return $"{prefix}{datePart}{runningNumber}";
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResOfficeObj> EditOfficeAndEmployee(ReqAddOfficeAndEmployeeObj req)
        {
            Office office = await context.Office
        .FirstOrDefaultAsync(x => x.OfficeId == req.OfficeId);

            if (office == null)
                //throw new Exception("Office not found");
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);

            // update office
            office.OfficeName = req.OfficeName;
            office.OfficeAddress = req.OfficeAddress;
            office.MainBranch = req.MainBranch;
            office.IsActive = req.IsActive;
            office.OfficeParentId = req.OfficeParentId;
            office.OfficePhoneNumber = req.OfficePhoneNumber;
            office.RefZipcodeId = req.RefZipcodeId;

            List<long> newIds = req.ListEmployeeObj?.Select(x => x.EmployeeId).ToList()
                         ?? new List<long>();

            // get current employees in office
            List<Employee> currentEmployees = await context.Employee
                .Where(x => x.OfficeId == office.OfficeId)
                .ToListAsync();

            List<long> currentIds = currentEmployees.Select(x => x.EmployeeId).ToList();

            // remove employees
            List<Employee> removed = currentEmployees.Where(x => !newIds.Contains(x.EmployeeId)).ToList();
            foreach (Employee emp in removed)
            {
                emp.OfficeId = null;
                emp.AssignedStatus = "Unassigned";
            }

            // add employee
            List<long> addedIds = newIds.Where(x => !currentIds.Contains(x)).ToList();

            List<Employee> addedEmployees = await context.Employee
                .Where(x => addedIds.Contains(x.EmployeeId))
                .ToListAsync();

            foreach (Employee e in addedEmployees)
            {
                if (e.EmployeeStatus != "Active")
                    //throw new Exception($"The employee {e.EmployeeId} is inactive");
                throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_INACTIVE, new[] { $"{e.EmployeeId}" });


                if (e.AssignedStatus != "Unassigned")
                    //throw new Exception($"The employee {e.EmployeeCode} has already been assigned");
                    throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_ASSIGNED, new[] { $"{e.EmployeeCode}" });


                if (e.OfficeId != null)
                    //throw new Exception($"The employee {e.EmployeeCode} has already been assigned to another office");
                    throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_ASSIGNED, new[] { $"{e.EmployeeCode}" });


                e.OfficeId = office.OfficeId;
                e.AssignedStatus = "Assigned";
            }

            // validate final state
            List<Employee> finalEmployees = await context.Employee
                .Where(x => x.OfficeId == office.OfficeId)
                .ToListAsync();

            if (finalEmployees.Count > 0 && finalEmployees.All(x => x.ContractStatus == "Intern"))
            {
                //throw new Exception("Office cannot be filled with only interns");
                throw new AdInsCustomException(ExceptionConstant.INTERN_ERROR);
            }

            await repository.SaveChangesAsync();

            return new ResOfficeObj
            {
                OfficeId = office.OfficeId,
                OfficeCode = office.OfficeCode,
                OfficeName = office.OfficeName,
                OfficeAddress = office.OfficeAddress,
                MainBranch = office.MainBranch,
                IsActive = office.IsActive,
                OfficeParentId = office.OfficeParentId,
                OfficePhoneNumber = office.OfficePhoneNumber,
                RefZipcodeId = office.RefZipcodeId,

                Employees = finalEmployees.Select(e => new ResEmployeeObj
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName,
                    EmployeeCode = e.EmployeeCode,
                    EmployeeStatus = e.EmployeeStatus,
                    AssignedStatus = e.AssignedStatus,
                    ContractStatus = e.ContractStatus,
                    OfficeId = e.OfficeId
                }).ToList()
            };
        }
    }
}