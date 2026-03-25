using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Req.Employee;
//using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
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

            //validasi KTP satu per orang
            var isKtpExist = await context.Employee
                .AnyAsync(x => x.KtpNo == req.KtpNo
                            && x.EmployeeCode != req.EmployeeCode);

            if (isKtpExist)
                throw new Exception("KTP No already exists");

            if (isEdit)
            {
                //edit
                employee = await context.Employee
                    .Include(x => x.EmployeeFamilies)
                    .Include(x => x.EmpTaxSchemes)
                    .FirstOrDefaultAsync(x => x.EmployeeCode == req.EmployeeCode);

                if (employee == null)
                    throw new Exception("Employee not found");

                // update fields
                employee.EmployeeName = req.EmployeeName;
                employee.OfficeId = req.OfficeId;
                employee.KtpNo = req.KtpNo;
                employee.Gender = req.Gender;
                employee.IsMarried = req.IsMarried;
                employee.JoinDt = req.JoinDt;
                employee.EmployeeAddress = req.EmployeeAddress;
                employee.EmployeePhoneNumber = req.EmployeePhoneNumber;
                employee.EmployeeCode = req.EmployeeCode;
                employee.ContractStatus = req.ContractStatus;
                employee.RefZipcodeId = req.RefZipcodeId;


                //delete range family
                if (employee.EmployeeFamilies.Any())
                    context.EmployeeFamily.RemoveRange(employee.EmployeeFamilies);

                //delete tax scheme lama
                if (employee.EmpTaxSchemes.Any())
                    context.EmpTaxScheme.RemoveRange(employee.EmpTaxSchemes);
            }
            else
            {
                //add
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

                    //default status
                    EmployeeStatus = "Active",
                    AssignedStatus = "Unassigned",

                    EmployeeFamilies = new List<EmployeeFamily>()
                };

                await context.Employee.AddAsync(employee);
            }

            //validasi untuk family
            if (req.ListEmployeeFamilies?.ListEmployeeFamilyObj == null)
                throw new Exception("Family data required");

            // insert family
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

            //save buat dapet EmployeeId
            await repository.SaveChangesAsync();

            //insert TaxScheme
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