using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.EmployeeFamily;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.Interface.TransactionObjectService;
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
        private TemplateContext context;
        private IRepository repository;
        private readonly IEmployeeTrObService iEmployeeTrObService;

        public EmployeeTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IEmployeeTrObService iEmployeeTrObService
            ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iEmployeeTrObService = iEmployeeTrObService;
        }



        [Decorate(typeof(TransactionHandler))]
        public async Task<Employee> AddEditEmployee(ReqAddEditEmployeeObj req)
        {
            ReqByIdObj reqById = new ReqByIdObj()
            {
                Id = req.EmployeeId
            };

            Employee existingEmployee = await iEmployeeTrObService.GetEmployeeByEmployeeId(reqById);


            Employee existKtp = await context.Employee.Where
                (x => x.KtpNo == req.KtpNo
                && x.EmployeeId != req.EmployeeId)
                .FirstOrDefaultAsync();


            if (existKtp != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_DATA);
            }

            // Add employee
            Employee resultEmployee;
            if (existingEmployee == null)
            {

                Employee addEmployee = new Employee()
                {
                    EmployeeName = req.EmployeeName.ToUpper(),
                    KtpNo = req.KtpNo,
                    IsMarried = req.IsMarried,
                    Gender = req.Gender.ToUpper(),
                    JoinDt = req.JoinDt,
                    EmployeeAddress = req.EmployeeAddress,
                    EmployeePhoneNumber = req.EmployeePhoneNumber,
                    ContractStatus = req.ContractStatus.ToUpper(),
                    RefZipcodeId = req.RefZipcodeId,
                    OfficeId = null,
                    EmployeeStatus = "Active",
                    AssignedStatus = "Unassigned",
                    EmployeeCode = await GenerateEmployeeCode()
                };

                // Add employee family 
                List<ReqEmployeeFamilyObj> listReq = req.EmployeeFamilyList.ListEmployeeFamily;
                foreach (ReqEmployeeFamilyObj family in listReq)
                {
                    EmployeeFamily newEmployeeFamily = new EmployeeFamily()
                    {
                        FamilyName = family.FamilyName,
                        RefFamilyRelationId = family.RefFamilyRelationId,
                        FamilyAddress = family.FamilyAddress,
                        FamilyPhoneNumber = family.FamilyPhoneNumber
                    };
                    addEmployee.EmployeeFamilies.Add(newEmployeeFamily);
                }
                await repository.AddAsync(addEmployee);
                await repository.SaveChangesAsync();
                await iEmployeeTrObService.SyncEmployeeTaxScheme(addEmployee);
                await AddEmployeeHistory(addEmployee, 1);
                resultEmployee = addEmployee;

                ReqAddAttendanceObj reqAttendance = new ReqAddAttendanceObj
                {
                    RequestDateTime = req.RequestDateTime,
                    EmployeeName = addEmployee.EmployeeName,
                    EmployeeNo = addEmployee.EmployeeCode
                };
            }


            else
            {
                // Edit employee
                existingEmployee.EmployeeName = req.EmployeeName.ToUpper();
                existingEmployee.KtpNo = req.KtpNo;
                existingEmployee.IsMarried = req.IsMarried;
                existingEmployee.Gender = req.Gender.ToUpper();
                existingEmployee.JoinDt = req.JoinDt;
                existingEmployee.EmployeeAddress = req.EmployeeAddress;
                existingEmployee.EmployeePhoneNumber = req.EmployeePhoneNumber;
                existingEmployee.ContractStatus = req.ContractStatus.ToUpper();
                existingEmployee.RefZipcodeId = req.RefZipcodeId;

                // Delete existing family
                var existingFamily = context.EmployeeFamily.Where(x => x.EmployeeId == req.EmployeeId).ToList();
                if (existingFamily.Any())
                {
                    context.EmployeeFamily.RemoveRange(existingFamily);
                }

                // Update family
                List<ReqEmployeeFamilyObj> listReq = req.EmployeeFamilyList.ListEmployeeFamily;
                foreach (ReqEmployeeFamilyObj family in listReq)
                {
                    EmployeeFamily newEmployeeFamily = new EmployeeFamily()
                    {
                        FamilyName = family.FamilyName,
                        RefFamilyRelationId = family.RefFamilyRelationId,
                        FamilyAddress = family.FamilyAddress,
                        FamilyPhoneNumber = family.FamilyPhoneNumber
                    };
                    existingEmployee.EmployeeFamilies.Add(newEmployeeFamily);
                }
                await iEmployeeTrObService.SyncEmployeeTaxScheme(existingEmployee);
                int nextSeq = await GetNextUpdateSeq(existingEmployee.EmployeeId);
                await AddEmployeeHistory(existingEmployee, nextSeq);
                resultEmployee = existingEmployee;
            }

            try
            {
                await repository.SaveChangesAsync();
                return resultEmployee;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }


        public async Task AddEmployeeHistory(Employee employee, int updateSeq)
        {
            ReqByIdObj reqById = new ReqByIdObj()
            {
                Id = employee.EmployeeId
            };

            EmployeeHistory lastHistory = await iEmployeeTrObService.GetLastHistoryByEmployeeId(reqById);

            bool hasChanged = lastHistory == null ||
                lastHistory.EmployeeName != employee.EmployeeName ||
                lastHistory.OfficeId != employee.OfficeId ||
                lastHistory.KtpNo != employee.KtpNo ||
                lastHistory.IsMarried != employee.IsMarried ||
                lastHistory.Gender != employee.Gender ||
                lastHistory.JoinDt != employee.JoinDt ||
                lastHistory.EmployeeAddress != employee.EmployeeAddress ||
                lastHistory.EmployeePhoneNumber != employee.EmployeePhoneNumber ||
                lastHistory.RefZipcodeId != employee.RefZipcodeId ||
                lastHistory.ContractStatus != employee.ContractStatus ||
                lastHistory.EmployeeStatus != employee.EmployeeStatus ||
                lastHistory.AssignedStatus != employee.AssignedStatus;

            if (hasChanged)
            {
                EmployeeHistory history = new EmployeeHistory()
                {
                    EmployeeId = employee.EmployeeId,
                    EmployeeName = employee.EmployeeName,
                    EmployeeCode = employee.EmployeeCode,
                    OfficeId = (employee.OfficeId == 0) ? null : employee.OfficeId,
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
                    UpdateSeq = updateSeq
                };
                await repository.AddAsync(history);
            }
        }


        public async Task<int> GetNextUpdateSeq(long employeeId)
        {
            int? lastSeq = await context.EmployeeHistory
                .Where(x => x.EmployeeId == employeeId)
                .MaxAsync(x => (int?)x.UpdateSeq);

            return (lastSeq ?? 0) + 1;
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


            return $"{sequenceName}{sequence.SeqNo.ToString("D4")}";
        }
    }
}
