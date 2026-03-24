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

            if (!string.IsNullOrEmpty(req.EmployeeCode))
            {
                employee = await context.Employee
                    .Include(x => x.EmployeeFamilies)
                    .FirstOrDefaultAsync(x => x.EmployeeCode == req.EmployeeCode);

                if (employee == null)
                    throw new Exception("data not found");

                // update
                employee.EmployeeName = req.EmployeeName;
                employee.OfficeId = req.OfficeId;
                employee.KtpNo = req.KtpNo;
                employee.Gender = req.Gender;
                employee.IsMarried = req.IsMarried;
                employee.JoinDt = req.JoinDt;
                employee.EmployeeAddress = req.EmployeeAddress;
                employee.EmployeePhoneNumber = req.EmployeePhoneNumber;
                employee.EmployeeStatus = req.EmployeeStatus;
                employee.ContractStatus = req.ContractStatus;
                employee.AssignedStatus = req.AssignedStatus;
                employee.RefZipcodeId = req.RefZipcodeId;

                // clear old family
                if (employee.EmployeeFamilies != null && employee.EmployeeFamilies.Any())
                {
                    context.EmployeeFamily.RemoveRange(employee.EmployeeFamilies);
                }
            }
            else // ADD
            {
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
                    EmployeeStatus = req.EmployeeStatus,
                    ContractStatus = req.ContractStatus,
                    AssignedStatus = req.AssignedStatus,
                    RefZipcodeId = req.RefZipcodeId,
                    UsrCrt = "SYSTEM",
                    DtmCrt = DateTime.Now,
                    UsrUpd = "SYSTEM",
                    DtmUpd = DateTime.Now,
                    EmployeeFamilies = new List<EmployeeFamily>()
                };

                await context.Employee.AddAsync(employee);
            }

            // VALIDATION
            if (req.ListEmployeeFamilies?.ListEmployeeFamilyObj == null)
                throw new Exception("Data not found");

            // ensure not null (for edit case)
            if (employee.EmployeeFamilies == null)
                employee.EmployeeFamilies = new List<EmployeeFamily>();

            // insert family
            foreach (var fam in req.ListEmployeeFamilies.ListEmployeeFamilyObj)
            {
                employee.EmployeeFamilies.Add(new EmployeeFamily
                {
                    FamilyName = fam.FamilyName,
                    RefFamilyRelationId = fam.RefFamilyRelationId,
                    FamilyAdress = fam.FamilyAdress,
                    FamilyPhoneNumber = fam.FamilyPhoneNumber,

                    UsrCrt = "SYSTEM",
                    DtmCrt = DateTime.Now,

                    UsrUpd = "SYSTEM",
                    DtmUpd = DateTime.Now,
                });
            }

            try
            {
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(
                    ex.InnerException?.Message ?? ex.Message
                );
            }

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
                    SeqNo = 1,

                    UsrCrt = "SYSTEM",
                    DtmCrt = DateTime.Now,

                    UsrUpd = "SYSTEM",
                    DtmUpd = DateTime.Now,
                };

                await context.MasterSequence.AddAsync(sequence);
            }
            else
            {
                sequence.SeqNo += 1;
            }


            return $"{sequenceName}{sequence.SeqNo.ToString("D4")}";
        }
    }
}