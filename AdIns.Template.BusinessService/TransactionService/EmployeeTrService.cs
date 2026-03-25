using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.EmployeeFamily;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using DocumentFormat.OpenXml.Drawing.Charts;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Formatting = Newtonsoft.Json.Formatting;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class EmployeeTrService: BaseService, IEmployeeTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private IEmployeeTrObService iEmployeeTrObService;
        private IIntegrationService iIntegrationService;
        private IConfiguration iConfiguration;

        public EmployeeTrService(TemplateContext context,
            IHttpContextAccessor httpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IEmployeeTrObService employeeTrObService,
            IIntegrationService integrationService,
            IConfiguration iConfiguration) : base(httpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iEmployeeTrObService = employeeTrObService;
            this.iIntegrationService = integrationService;
            this.iConfiguration = iConfiguration;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditEmployee(ReqAddEditEmployeeObj request)
        {
            // 🔹 CASE 1: ADD
            if (request.EmployeeId == null || request.EmployeeId == 0)
            {
                await ValidateEmployee(request);

                var employee = new Employee
                {
                    EmployeeName = request.EmployeeName,
                    EmployeeCode = await GenerateEmployeeCode(),
                    KtpNo = request.KtpNo,
                    Gender = request.Gender,
                    IsMarried = request.IsMarried,
                    JoinDate = request.JoinDate,
                    EmployeeAddress = request.EmployeeAddress,
                    EmployeePhoneNumber = request.EmployeePhoneNumber,
                    RefZipcodeId = request.RefZipcodeId,
                    ContractStatus = request.ContractStatus,
                    EmployeeStatus = "Active",
                    AssignedStatus = "Unassigned",
                    OfficeId = null
                };

                await repository.AddAsync(employee);
                await repository.SaveChangesAsync();

                await AddEmployeeFamilies(employee.EmployeeId, request.Families);
                await AddEmployeeTax(employee.EmployeeId, request.ContractStatus);
                await AddEmployeeHistory(employee);

                ReqAddAttendanceObj reqAddAttendanceObj = new ReqAddAttendanceObj()
                {
                    EmployeeName = employee.EmployeeName,
                    EmployeeCode = employee.EmployeeCode,
                };
                SendToRabbitMq(reqAddAttendanceObj);
            }
            // 🔹 CASE 2: EDIT
            else
            {
                var employee = await context.Employees
                    .Include(x => x.EmployeeFamilies)
                    .Include(x => x.EmployeeHistories)
                    .FirstOrDefaultAsync(x => x.EmployeeId == request.EmployeeId);

                if (employee == null)
                    throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_NOT_FOUND);

                await ValidateEditEmployee(request, employee);

                // update field
                employee.EmployeeName = request.EmployeeName;
                employee.KtpNo = request.KtpNo;
                employee.Gender = request.Gender;
                employee.IsMarried = request.IsMarried;
                employee.JoinDate = request.JoinDate;
                employee.EmployeeAddress = request.EmployeeAddress;
                employee.EmployeePhoneNumber = request.EmployeePhoneNumber;
                employee.RefZipcodeId = request.RefZipcodeId;

                // 🔥 contract check
                if (employee.ContractStatus != request.ContractStatus)
                {
                    await ResetEmployeeTax(employee.EmployeeId, request.ContractStatus);
                    employee.ContractStatus = request.ContractStatus;
                }

                await SyncEmployeeFamilies(employee, request.Families);
                await AddEmployeeHistory(employee);
            }

            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task ResignEmployee(ReqByIdObj request)
        {
            ReqByIdObj reqByIdObj = new ReqByIdObj() { Id = request.Id };

            Employee employee = iEmployeeTrObService.GetEmployeeEntById(reqByIdObj).Result;

            if (employee == null)
                throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_NOT_FOUND);

            employee.EmployeeStatus = "Inactive";
            employee.AssignedStatus = "Unassigned";
            employee.OfficeId = null;

            try
            {
                await AddEmployeeHistory(employee);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }
        
        [Decorate(typeof(TransactionHandler))]
        public async Task AddEmployeeHistory(Employee employee)
        {
            int lastSeq = await context.EmployeeHistories.Where(x => x.EmployeeCode == employee.EmployeeCode)
                    .AsNoTracking().MaxAsync(x => (int?)x.UpdateSeq) ?? 0;
            employee.EmployeeHistories.Add(new EmployeeHistory
            {
                EmployeeId = employee.EmployeeId,
                EmployeeName = employee.EmployeeName,
                EmployeeCode = employee.EmployeeCode,
                OfficeId = employee.OfficeId,
                KtpNo = employee.KtpNo,
                Gender = employee.Gender,
                IsMarried = employee.IsMarried,
                JoinDate = employee.JoinDate,
                EmployeeAddress = employee.EmployeeAddress,
                EmployeePhoneNumber = employee.EmployeePhoneNumber,
                EmployeeStatus = employee.EmployeeStatus,
                ContractStatus = employee.ContractStatus,
                AssignedStatus = employee.AssignedStatus,
                RefZipcodeId = employee.RefZipcodeId,
                UpdateSeq = lastSeq + 1
            });
        }
        
        private async Task ValidateEmployee(ReqAddEditEmployeeObj request)
        {
            var isExist = await context.Employees
                .AnyAsync(x => x.KtpNo == request.KtpNo);

            if (isExist)
                throw new AdInsCustomException(ExceptionConstant.DUPL_KTP);
        }

        private async Task ValidateEditEmployee(ReqAddEditEmployeeObj request, Employee employee)
        {
            var isExist = await context.Employees
                .AnyAsync(x => x.KtpNo == request.KtpNo && x.EmployeeId != request.EmployeeId);

            if (isExist)
                throw new AdInsCustomException(ExceptionConstant.DUPL_KTP);
        }

        private async Task AddEmployeeFamilies(long employeeId, List<ReqEmployeeFamilyObj> emp)
        {
            if (emp == null || !emp.Any())
                return;

            foreach (var item in emp)
            {
                var family = new EmployeeFamily
                {
                    EmployeeId = employeeId,
                    FamilyName = item.FamilyName,
                    RefFamilyRelationId = item.RefFamilyRelationId,
                    FamilyAdress = item.FamilyAddress,
                    FamilyPhoneNumber = item.FamilyPhoneNumber
                };

                await repository.AddAsync(family);
            }
        }

        private async Task SyncEmployeeFamilies(Employee employee, List<ReqEmployeeFamilyObj> requestFamilies)
        {
            requestFamilies = requestFamilies ?? new List<ReqEmployeeFamilyObj>();

            var existingFamilies = employee.EmployeeFamilies.ToList();

            // 🔹 DELETE
            var toDelete = existingFamilies
                .Where(db => !requestFamilies.Any(req => req.EmployeeFamilyId == db.EmployeeFamilyId))
                .ToList();

            foreach (var item in toDelete)
            {
                context.EmployeeFamilies.Remove(item);
            }

            // 🔹 ADD / UPDATE
            foreach (var item in requestFamilies)
            {
                var existing = existingFamilies
                    .FirstOrDefault(x => x.EmployeeFamilyId == item.EmployeeFamilyId);

                if (existing == null)
                {
                    // ADD
                    var newFamily = new EmployeeFamily
                    {
                        EmployeeId = employee.EmployeeId,
                        FamilyName = item.FamilyName,
                        RefFamilyRelationId = item.RefFamilyRelationId,
                        FamilyAdress = item.FamilyAddress,
                        FamilyPhoneNumber = item.FamilyPhoneNumber
                    };

                    await repository.AddAsync(newFamily);
                }
                else
                {
                    // UPDATE
                    existing.FamilyName = item.FamilyName;
                    existing.RefFamilyRelationId = item.RefFamilyRelationId;
                    existing.FamilyAdress = item.FamilyAddress;
                    existing.FamilyPhoneNumber = item.FamilyPhoneNumber;
                }
            }
        }

        private async Task AddEmployeeTax(long employeeId, string contractStatus)
        {
            var taxList = await context.RefTaxSchemes
                .Where(x => x.ContractStatus == contractStatus)
                .ToListAsync();

            foreach (var tax in taxList)
            {
                var empTax = new EmpTaxScheme
                {
                    EmployeeId = employeeId,
                    RefTaxSchemeId = tax.RefTaxSchemeId,
                    EmpItemKey = tax.ItemKey
                };

                await repository.AddAsync(empTax);
            }
        }

        private async Task ResetEmployeeTax(long employeeId, string contractStatus)
        {
            // DELETE OLD
            var existingTax = await context.EmpTaxSchemes
                .Where(x => x.EmployeeId == employeeId)
                .ToListAsync();

            foreach (var item in existingTax)
            {
                context.EmpTaxSchemes.Remove(item);
            }

            // ADD NEW
            var taxList = await context.RefTaxSchemes
                .Where(x => x.ContractStatus == contractStatus)
                .ToListAsync();

            foreach (var tax in taxList)
            {
                var empTax = new EmpTaxScheme
                {
                    EmployeeId = employeeId,
                    RefTaxSchemeId = tax.RefTaxSchemeId,
                    EmpItemKey = tax.ItemKey
                };

                await repository.AddAsync(empTax);
            }
        }

        private async void SendToRabbitMq(ReqAddAttendanceObj reqAddAttendanceObj)
        {
            await iIntegrationService.SendToRabbitMqDirectForTrxLogging(
                CommonConstant.INTEGRATION_MAPPING_CODE_SEND_EMPLOYEE_ATTENDANCE_DATA,
                iConfiguration[CommonConstant.SEND_ADD_EMPLOYEE_ATTENDANCE_DATA_EXCHANGE_NAME],
                iConfiguration[CommonConstant.SEND_ADD_EMPLOYEE_ATTENDANCE_DATA_ROUTE_KEY],
                new IntegrationRabbitMqHandlerObj()
                {
                    Payload = JsonConvert.SerializeObject(reqAddAttendanceObj, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }),
                    IntegrationMapCode = CommonConstant.INTEGRATION_MAPPING_CODE_SEND_EMPLOYEE_ATTENDANCE_DATA,
                    SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                    TrxNo = Guid.NewGuid().ToString()
                });
        }
        
        private async Task<string> GenerateEmployeeCode()
        {
            const string prefix = "EMP";
            string todayStr = DateTime.Now.ToString("yyMMdd");
            var ms = await context.MasterSequences
                .FirstOrDefaultAsync(x =>
                    x.MasterSeqCode == prefix &&
                    x.SequenceName == "EMPLOYEE");
            int nextSeq;

            if (ms == null)
            {
                nextSeq = 1;
                ms = new MasterSequence
                {
                    MasterSeqCode = prefix,
                    SequenceName = "EMPLOYEE",
                    SeqNo = nextSeq
                };
                await repository.AddAsync(ms);
            }
            else
            {
                ms.SeqNo += 1;
                nextSeq = ms.SeqNo;
            }

            await repository.SaveChangesAsync();
            return $"{prefix}{todayStr}{nextSeq:D4}";
        }
    }
}
