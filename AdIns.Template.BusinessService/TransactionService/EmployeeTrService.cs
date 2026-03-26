using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Req.Employee;
using AdIns.Template.DTO.Req.Generic;

//using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class EmployeeTrService : BaseService, IEmployeeTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;

        public EmployeeTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Employee> AddEditEmployee(ReqAddEditEmployeeObj req)
        {
            Employee employee;
            bool isEdit = !string.IsNullOrEmpty(req.EmployeeCode);

            // Validate KTP uniqueness
            var isKtpExist = await context.Employee
                .AnyAsync(x => x.KtpNo == req.KtpNo && x.EmployeeCode != req.EmployeeCode);

            if (isKtpExist)
                throw new Exception("KTP No already exists");

            if (isEdit)
            {
                employee = await context.Employee
                    .Include(x => x.EmployeeFamilies)
                    .Include(x => x.EmpTaxSchemes)
                    .FirstOrDefaultAsync(x => x.EmployeeCode == req.EmployeeCode);

                if (employee == null)
                    throw new Exception("Employee not found");

                // Update employee fields
                employee.EmployeeName = req.EmployeeName;
                employee.OfficeId = req.OfficeId;
                employee.KtpNo = req.KtpNo;
                employee.Gender = req.Gender;
                employee.IsMarried = req.IsMarried;
                employee.JoinDt = req.JoinDt;
                employee.EmployeeAddress = req.EmployeeAddress;
                employee.EmployeePhoneNumber = req.EmployeePhoneNumber;
                employee.ContractStatus = req.ContractStatus;
                employee.RefZipcodeId = req.RefZipcodeId;

                // Delete old families & tax schemes
                if (employee.EmployeeFamilies.Any())
                    context.EmployeeFamily.RemoveRange(employee.EmployeeFamilies);
                if (employee.EmpTaxSchemes.Any())
                    context.EmpTaxScheme.RemoveRange(employee.EmpTaxSchemes);
            }
            else
            {
                // Add new employee
                employee = new Employee
                {
                    EmployeeCode = await GenerateEmployeeCode(),
                    EmployeeName = req.EmployeeName,
                    OfficeId = req.OfficeId,
                    KtpNo = req.KtpNo,
                    Gender = req.Gender,
                    IsMarried = req.IsMarried,
                    JoinDt = req.JoinDt,
                    EmployeeAddress = req.EmployeeAddress,
                    EmployeePhoneNumber = req.EmployeePhoneNumber,
                    ContractStatus = req.ContractStatus,
                    RefZipcodeId = req.RefZipcodeId,
                    EmployeeStatus = "Active",
                    AssignedStatus = "Unassigned",
                    EmployeeFamilies = new List<EmployeeFamily>()
                };

                await context.Employee.AddAsync(employee);
            }

            // Insert family records
            if (req.ListEmployeeFamilies?.ListEmployeeFamilyObj == null)
                throw new Exception("Family data required");

            foreach (var fam in req.ListEmployeeFamilies.ListEmployeeFamilyObj)
            {
                employee.EmployeeFamilies.Add(new EmployeeFamily
                {
                    FamilyName = fam.FamilyName,
                    RefFamilyRelationId = fam.RefFamilyRelationId,
                    FamilyAdress = fam.FamilyAdress,
                    FamilyPhoneNumber = fam.FamilyPhoneNumber
                });
            }

            await repository.SaveChangesAsync();

            // Insert tax schemes based on ContractStatus
            var taxSchemes = await context.RefTaxScheme
                .Where(x => x.ContractStatus == employee.ContractStatus)
                .ToListAsync();

            foreach (var tax in taxSchemes)
            {
                await context.EmpTaxScheme.AddAsync(new EmpTaxScheme
                {
                    EmployeeId = employee.EmployeeId,
                    RefTaxSchemeId = tax.RefTaxSchemeId,
                    EmpItemKey = tax.ItemKey
                });
            }

            await repository.SaveChangesAsync();

            // Insert into EmployeeHistory
            int lastSequence = await context.EmployeeHistory
                .Where(x => x.EmployeeCode == employee.EmployeeCode)
                .OrderByDescending(x => x.UpdateSeq)
                .Select(x => x.UpdateSeq)
                .FirstOrDefaultAsync();

            var history = new EmployeeHistory
            {
                EmployeeId = employee.EmployeeId,
                EmployeeName = employee.EmployeeName,
                EmployeeCode = employee.EmployeeCode,
                OfficeId = employee.OfficeId,
                KtpNo = employee.KtpNo,
                IsMarried = employee.IsMarried,
                Gender = employee.Gender,
                JoinDt = employee.JoinDt,
                EmployeeAddress = employee.EmployeeAddress,
                EmployeePhoneNumber = employee.EmployeePhoneNumber,
                RefZipcodeId = employee.RefZipcodeId,
                ContractStatus = employee.ContractStatus,
                EmployeeStatus = employee.EmployeeStatus,
                AssignedStatus = employee.AssignedStatus,
                UpdateSeq = lastSequence + 1
            };

            await context.EmployeeHistory.AddAsync(history);
            await repository.SaveChangesAsync();

            return employee;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Employee> ResignEmployee(ReqByCodeObj req)
        {
            var employee = await context.Employee
                .FirstOrDefaultAsync(x => x.EmployeeCode == req.Code);

            if (employee == null)
                throw new Exception("Employee not found");

            // update resign state
            employee.EmployeeStatus = "Inactive";
            employee.AssignedStatus = "Unassigned";
            employee.OfficeId = null;

            // save employee update first
            await repository.SaveChangesAsync();

            // get last history sequence
            int lastSequence = await context.EmployeeHistory
                .Where(x => x.EmployeeCode == employee.EmployeeCode)
                .OrderByDescending(x => x.UpdateSeq)
                .Select(x => x.UpdateSeq)
                .FirstOrDefaultAsync();

            // insert into history (same pattern as Edit)
            var history = new EmployeeHistory
            {
                EmployeeId = employee.EmployeeId,
                EmployeeName = employee.EmployeeName,
                EmployeeCode = employee.EmployeeCode,
                OfficeId = employee.OfficeId,
                KtpNo = employee.KtpNo,
                IsMarried = employee.IsMarried,
                Gender = employee.Gender,
                JoinDt = employee.JoinDt,
                EmployeeAddress = employee.EmployeeAddress,
                EmployeePhoneNumber = employee.EmployeePhoneNumber,
                RefZipcodeId = employee.RefZipcodeId,
                ContractStatus = employee.ContractStatus,
                EmployeeStatus = employee.EmployeeStatus,
                AssignedStatus = employee.AssignedStatus,
                UpdateSeq = lastSequence + 1
            };

            await context.EmployeeHistory.AddAsync(history);
            await repository.SaveChangesAsync();

            return employee;
        }

        private async Task<string> GenerateEmployeeCode()
        {
            string prefix = "EMP";
            string datePart = DateTime.Now.ToString("yyMMdd");
            string sequenceName = $"{prefix}{datePart}";

            var sequence = await context.MasterSequence
                .FirstOrDefaultAsync(x => x.SequenceName == sequenceName);

            if (sequence == null)
            {
                sequence = new MasterSequence
                {
                    MasterSeqCode = prefix,
                    SequenceName = sequenceName,
                    SeqNo = 1
                };

                await context.MasterSequence.AddAsync(sequence);
            }
            else
            {
                sequence.SeqNo += 1;
            }

            await repository.SaveChangesAsync();
            return $"{sequenceName}{sequence.SeqNo.ToString("D4")}";
        }
    }
}