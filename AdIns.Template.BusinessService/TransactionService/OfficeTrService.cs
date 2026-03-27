using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel;
using AdIns.Template.DTO.Request.Office;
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
        private readonly TemplateContext context;
        private readonly IRepository repository;

        public OfficeTrService(
            TemplateContext context,
            Func<BaseDbContext, IRepository> repository,
            IHttpContextAccessor accessor)
            : base(accessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        #region MASTER SEQUENCE
        private async Task<string> GenerateOfficeCode()
        {
            const string prefix = "OFF";
            string today = DateTime.Now.ToString("yyMMdd");
            string masterCode = $"{prefix}{today}";

            var seq = await context.MasterSequence
                .FirstOrDefaultAsync(x =>
                    x.MasterSeqCode == masterCode &&
                    x.SequenceName == "OFFICE");

            int nextSeq;

            if (seq == null)
            {
                nextSeq = 1;

                seq = new MasterSequence
                {
                    MasterSeqCode = masterCode,
                    SequenceName = "OFFICE",
                    SeqNo = nextSeq
                };

                await repository.AddAsync(seq);
            }
            else
            {
                seq.SeqNo += 1;
                nextSeq = seq.SeqNo;
            }

            await repository.SaveChangesAsync();

            return $"{prefix}{today}{nextSeq:D4}";
        }
        #endregion

        #region ADD OFFICE
        [Decorate(typeof(TransactionHandler))]
        public async Task AddOffice(ReqAddOfficeObj req)
        {
            // Validation Parent
            await ValidateOfficeParent(req.MainBranch, req.OfficeParentId);

            // Validation Intern Composition
            var empIds = await context.Employee
                .Where(x => req.Employees.Select(e => e.EmployeeCode).Contains(x.EmployeeCode))
                .Select(x => x.EmployeeId)
                .ToListAsync();

            await ValidateInternComposition(empIds);

            // Generate Office Code
            string officeCode = await GenerateOfficeCode();

            var office = new Office
            {
                OfficeCode = officeCode,
                OfficeName = req.OfficeName,
                MainBranch = req.MainBranch,
                OfficeParentId = req.MainBranch ? null : req.OfficeParentId,
                OfficeAddress = req.OfficeAddress,
                OfficePhoneNumber = req.OfficePhoneNumber,
                RefZipcodeId = req.RefZipcodeId,
                IsActive = true
            };

            await repository.AddAsync(office);
            await repository.SaveChangesAsync();

            // Assign Employees
            if (req.Employees != null)
            {
                foreach (var emp in req.Employees)
                {
                    var employee = await context.Employee
                        .FirstOrDefaultAsync(x => x.EmployeeCode == emp.EmployeeCode);

                    if (employee == null)
                        throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, "Employee");

                    if (employee.EmployeeStatus != "Active")
                        throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_NOT_ACTIVE);

                    if (employee.OfficeId != null)
                        throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_ALREADY_ASSIGNED);

                    employee.OfficeId = office.OfficeId;
                    employee.AssignedStatus = "Assigned";
                }
            }

            await repository.SaveChangesAsync();
        }
        #endregion

        #region EDIT OFFICE
        [Decorate(typeof(TransactionHandler))]
        public async Task EditOffice(ReqEditOfficeObj req)
        {
            var office = await context.Office
                .FirstOrDefaultAsync(x => x.OfficeId == req.OfficeId);

            if (office == null)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, "Office");

            // Validate Parent
            await ValidateOfficeParent(office.MainBranch, req.OfficeParentId);

            // Validate Intern Composition
            var newEmployeeIds = await context.Employee
                .Where(x => req.Employees.Select(e => e.EmployeeCode).Contains(x.EmployeeCode))
                .Select(x => x.EmployeeId)
                .ToListAsync();

            await ValidateInternComposition(newEmployeeIds);

            // Update Office Info
            office.OfficeName = req.OfficeName;
            office.OfficeParentId = req.OfficeParentId;
            office.OfficeAddress = req.OfficeAddress;
            office.OfficePhoneNumber = req.OfficePhoneNumber;
            office.RefZipcodeId = req.RefZipcodeId;

            // Existing Employees
            var existingEmployees = await context.Employee
                .Where(x => x.OfficeId == office.OfficeId)
                .ToListAsync();

            // Remove employees
            foreach (var emp in existingEmployees)
            {
                if (!newEmployeeIds.Contains(emp.EmployeeId))
                {
                    emp.OfficeId = null;
                    emp.AssignedStatus = "Unassigned";
                }
            }

            // Add employees
            foreach (var empId in newEmployeeIds)
            {
                var employee = await context.Employee
                    .FirstOrDefaultAsync(x => x.EmployeeId == empId);

                if (employee == null)
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, "Employee");

                if (employee.EmployeeStatus != "Active")
                    throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_NOT_ACTIVE);

                if (employee.OfficeId == null)
                {
                    employee.OfficeId = office.OfficeId;
                    employee.AssignedStatus = "Assigned";
                }
                else if (employee.OfficeId != office.OfficeId)
                {
                    throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_ALREADY_ASSIGNED);
                }
            }

            await repository.SaveChangesAsync();
        }
        #endregion

        private async Task ValidateOfficeParent(bool mainBranch, long? officeParentId)
        {
            if (mainBranch)
            {
                if (officeParentId != null)
                    throw new AdInsCustomException(ExceptionConstant.MAIN_BRANCH_PARENT);
            }
            else
            {
                if (officeParentId == null)
                    throw new AdInsCustomException(ExceptionConstant.BRANCH_PARENT_REQUIRED);

                var parent = await context.Office
                    .FirstOrDefaultAsync(x => x.OfficeId == officeParentId && x.MainBranch);

                if (parent == null)
                    throw new AdInsCustomException(ExceptionConstant.INVALID_PARENT);
            }
        }

        private async Task ValidateInternComposition(List<long> employeeIds)
        {
            if (employeeIds == null || employeeIds.Count == 0)
                return;

            var employees = await context.Employee
                .Where(x => employeeIds.Contains(x.EmployeeId))
                .ToListAsync();

            if (employees.All(x => x.ContractStatus == "Intern"))
                throw new AdInsCustomException(ExceptionConstant.OFFICE_ALL_INTERN);
        }
    }
}