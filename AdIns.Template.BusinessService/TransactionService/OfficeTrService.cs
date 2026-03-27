using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Req.Generic;
using AdIns.Template.DTO.Req.Office;
using AdIns.Template.DTO.Res.Employee;
using AdIns.Template.DTO.Res.Office;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.Formula.Constant;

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
        public async Task<ResOfficeObj> AddOfficeAndEmployees(ReqAddOfficeAndEmployeesObj req)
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
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);

            List<Employee> employees = await context.Employee
                .Where(x => employeeIds.Contains(x.EmployeeId))
                .AsTracking()
                .ToListAsync();

            //exception taruh as atas as possible -> biar efisien n ga boros resources 
            if (employees.Count > 0 && employees.All(x => x.ContractStatus == "Intern"))
            {
                throw new AdInsCustomException(ExceptionConstant.ONLY_INTERNS);
            }

            foreach (Employee e in employees)
            {
                if (e.EmployeeStatus != "Active")
                    throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_INACTIVE);

                if (e.AssignedStatus != "Unassigned")
                    throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_ASSIGNED); //bisa dijaga di fe aja (show employee yg unassigned aja)

                if (e.OfficeId != null)
                    throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_ASSIGNED);

                e.OfficeId = newOffice.OfficeId;
                e.AssignedStatus = "Assigned";
                //await InsertEmployeeHistory(e);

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

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResOfficeObj> EditOfficeAndEmployees(ReqEditOfficeAndEmployeesObj req)
        {
            Office office = await context.Office
        .FirstOrDefaultAsync(x => x.OfficeId == req.OfficeId);

            if (office == null)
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
                    throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_INACTIVE);

                if (e.AssignedStatus != "Unassigned")
                    throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_ASSIGNED);

                if (e.OfficeId != null)
                    throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_ASSIGNED);

                e.OfficeId = office.OfficeId;
                e.AssignedStatus = "Assigned";
                //await InsertEmployeeHistory(e);
            }

            // validate final state
            List<Employee> finalEmployees = await context.Employee
                .Where(x => x.OfficeId == office.OfficeId)
                .ToListAsync();

            if (finalEmployees.Count > 0 && finalEmployees.All(x => x.ContractStatus == "Intern"))
            {
                throw new AdInsCustomException(ExceptionConstant.ONLY_INTERNS);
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

        //private async Task InsertEmployeeHistory(Employee employee)
        //{
        //    int lastSequence = await context.EmployeeHistory
        //        .Where(x => x.EmployeeCode == employee.EmployeeCode)
        //        .OrderByDescending(x => x.UpdateSeq)
        //        .Select(x => x.UpdateSeq)
        //        .FirstOrDefaultAsync();

        //    EmployeeHistory history = new EmployeeHistory
        //    {
        //        EmployeeId = employee.EmployeeId,
        //        EmployeeName = employee.EmployeeName,
        //        EmployeeCode = employee.EmployeeCode,
        //        OfficeId = employee.OfficeId,
        //        KtpNo = employee.KtpNo,
        //        IsMarried = employee.IsMarried,
        //        Gender = employee.Gender,
        //        JoinDt = employee.JoinDt,
        //        EmployeeAddress = employee.EmployeeAddress,
        //        EmployeePhoneNumber = employee.EmployeePhoneNumber,
        //        RefZipcodeId = employee.RefZipcodeId,
        //        ContractStatus = employee.ContractStatus,
        //        EmployeeStatus = employee.EmployeeStatus,
        //        AssignedStatus = employee.AssignedStatus,
        //        UpdateSeq = lastSequence + 1
        //    };

        //    await repository.AddAsync(history);
        //    await repository.SaveChangesAsync();
        //}
    }
}