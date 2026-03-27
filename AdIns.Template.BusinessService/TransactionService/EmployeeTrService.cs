using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.request.attendance;
using AdIns.Template.DTO.request.employee;
using AdIns.Template.DTO.request.general;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace AdIns.Template.BusinessService.TransactionService
{
        public class EmployeeTrService : BaseService, IEmployeeTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IEmployeeTrObService employeeTrObService;
         private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;

        public EmployeeTrService(
            TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IEmployeeTrObService employeeTrObService,
            IIntegrationService iIntegrationService,
            IConfiguration iConfiguration
        ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.employeeTrObService = employeeTrObService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditEmployee(ReqAddEditEmployeeObj req)
        {
            try
            {
                if (string.IsNullOrEmpty(req.EmployeeName))
                    throw new Exception("EmployeeName wajib diisi");

                if (string.IsNullOrEmpty(req.KtpNo))
                    throw new Exception("KtpNo wajib diisi");

                if (req.RefZipcodeId == null)
                    throw new Exception("RefZipcodeId wajib diisi");
                
                var existingKtpEmployee = await context.Employees
                    .FirstOrDefaultAsync(x => x.KtpNo == req.KtpNo);

                if (existingKtpEmployee != null)
                {
                    if (string.IsNullOrEmpty(req.EmployeeCode))
                        throw new Exception("KTP sudah terdaftar");

                    if (existingKtpEmployee.EmployeeCode != req.EmployeeCode)
                        throw new Exception("KTP sudah digunakan oleh employee lain");
                }

                string contractStatus = NormalizeContractStatus(req.ContractStatus);

                Employee employee;

                if (string.IsNullOrEmpty(req.EmployeeCode))
                {   
                    string empCode = await employeeTrObService.GenerateEmployeeCode();

                    employee = new Employee
                    {
                        EmployeeCode = empCode,
                        EmployeeName = req.EmployeeName,
                        ContractStatus = contractStatus,
                        OfficeId = req.OfficeId,
                        KtpNo = req.KtpNo,
                        Gender = req.Gender,
                        IsMarried = req.IsMarried ?? false,
                        JoinDt = req.JoinDt,
                        EmployeeAddress = req.EmployeeAddress,
                        EmployeePhoneNumber = req.EmployeePhoneNumber,
                        RefZipcodeId = req.RefZipcodeId.Value,
                        EmployeeStatus = CommonConstant.EMPLOYEE_STATUS_ACTIVE,
                        AssignedStatus = req.OfficeId != null
                            ? CommonConstant.ASSIGNED_STATUS_ASSIGNED
                            : CommonConstant.ASSIGNED_STATUS_UNASSIGNED
                    };

                    await repository.AddAsync(employee);
                    await repository.SaveChangesAsync();

                    await InsertEmployeeFamily(employee.EmployeeId, req.EmployeeFamilies);
                    await InsertEmpTax(employee.EmployeeId, contractStatus);

                    // await repository.SaveChangesAsync();

                    await InsertEmployeeHistory(employee);
                    await repository.SaveChangesAsync();

                    ReqAddAttendanceObj reqAttendance = new ReqAddAttendanceObj
                    {
                        RequestDateTime = req.RequestDateTime,
                        EmployeeName = employee.EmployeeName,
                        EmployeeNo = employee.EmployeeCode
                    };

                    await iIntegrationService.SendToRabbitMqDirectForTrxLogging(
                        CommonConstant.INTEGRATION_MAPPING_CODE_SEND_ADD_ATTENDANCE_DATA,
                        iConfiguration[CommonConstant.ADD_ATTENDANCE_EXCHANGE_NAME], iConfiguration[CommonConstant.SEND_ADD_ATTENDANCE_DATA_ROUTE_KEY],
                        new IntegrationRabbitMqHandlerObj()
                        {
                            Payload = JsonConvert.SerializeObject(reqAttendance, Formatting.None,
                                new JsonSerializerSettings()
                                {
                                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                                }),
                            IntegrationMapCode = CommonConstant.INTEGRATION_MAPPING_CODE_SEND_ADD_ATTENDANCE_DATA,
                            SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                            TrxNo = Guid.NewGuid().ToString()
                        });
                        
                }

                else
                {
                    employee = await context.Employees
                        .FirstOrDefaultAsync(x => x.EmployeeCode == req.EmployeeCode);
                    
                    string oldContractStatus = employee.ContractStatus;

                    if (employee == null)
                        throw new Exception("Employee tidak ditemukan");

                    employee.EmployeeName = req.EmployeeName;
                    employee.ContractStatus = contractStatus;
                    employee.OfficeId = req.OfficeId;
                    employee.KtpNo = req.KtpNo;
                    employee.Gender = req.Gender;
                    employee.IsMarried = req.IsMarried ?? employee.IsMarried;
                    employee.JoinDt = req.JoinDt;
                    employee.EmployeeAddress = req.EmployeeAddress;
                    employee.EmployeePhoneNumber = req.EmployeePhoneNumber;
                    employee.RefZipcodeId = req.RefZipcodeId ?? employee.RefZipcodeId;

                    employee.AssignedStatus = req.OfficeId != null
                        ? CommonConstant.ASSIGNED_STATUS_ASSIGNED
                        : CommonConstant.ASSIGNED_STATUS_UNASSIGNED;

                    var oldFamily = await context.EmployeeFamilies
                        .Where(x => x.EmployeeId == employee.EmployeeId)
                        .ToListAsync();
                    context.EmployeeFamilies.RemoveRange(oldFamily);

                    if (oldContractStatus != contractStatus)
                        {
                            var oldTax = await context.EmpTaxSchemes
                                .Where(x => x.EmployeeId == employee.EmployeeId)
                                .ToListAsync();

                            context.EmpTaxSchemes.RemoveRange(oldTax);

                            await repository.SaveChangesAsync(); 

                            await InsertEmpTax(employee.EmployeeId, contractStatus);
                        }
                    await InsertEmployeeFamily(employee.EmployeeId, req.EmployeeFamilies);

                    // await repository.SaveChangesAsync();

                    await InsertEmployeeHistory(employee);
                    await repository.SaveChangesAsync();
                }
            }
            catch (DbUpdateException dbEx)
            {
                var inner = dbEx.InnerException != null ? dbEx.InnerException.Message : "No inner exception";
                throw new Exception($"Database update failed: {dbEx.Message} | Inner: {inner}", dbEx);
            }
            catch (Exception ex)
            {
                throw new Exception($"AddEditEmployee failed: | at step {ex.StackTrace} |  {ex.Message}", ex);
            }
        }

        private string NormalizeContractStatus(string input)
        {
            if (string.IsNullOrEmpty(input))
                throw new Exception("Contract status wajib diisi");

            string value = input.ToUpper();

            switch (value)
            {
                case "INTERN":
                    return CommonConstant.CONTRACT_STATUS_INTERN;
                case "KONTRAK":
                    return CommonConstant.CONTRACT_STATUS_KONTRAK;
                case "TETAP":
                    return CommonConstant.CONTRACT_STATUS_TETAP;
                default:
                    throw new Exception("Contract status tidak valid");
            }
        }

        private async Task InsertEmployeeFamily(long employeeId, List<ReqEmployeeFamilyObj> familyList)
        {
            if (familyList == null || !familyList.Any())
                return;

            foreach (var f in familyList)
            {
                await repository.AddAsync(new EmployeeFamily
                {
                    EmployeeId = employeeId,
                    RefFamilyRelationId = f.RefFamilyRelationId,
                    FamilyName = f.FamilyName,
                    FamilyAddress = f.FamilyAddress,
                    FamilyPhoneNumber = f.FamilyPhoneNumber
                });
            }
        }

        private async Task InsertEmpTax(long employeeId, string contractStatus)
        {
            var taxSchemes = await context.RefTaxSchemes
                .Where(x => x.ContractStatus == contractStatus)
                .ToListAsync();

            if (!taxSchemes.Any())
                throw new Exception("Tax scheme tidak ditemukan");

            foreach (var tax in taxSchemes)
            {
                await repository.AddAsync(new EmpTaxScheme
                {
                    EmployeeId = employeeId,
                    RefTaxSchemeId = tax.RefTaxSchemeId,
                    EmpItemKey = tax.ItemKey
                });
            }
        }

        public async Task InsertEmployeeHistory(Employee employee)
        {
            if (employee == null)
                return;

            int lastSeq = await context.EmployeeHistories
                .Where(x => x.EmployeeId == employee.EmployeeId)
                .OrderByDescending(x => x.UpdateSeq)
                .Select(x => x.UpdateSeq)
                .FirstOrDefaultAsync();

            var zipcode = await context.RefZipcodes
                .AsNoTracking()
                .FirstOrDefaultAsync(z => z.RefZipcodeId == employee.RefZipcodeId);

            await repository.AddAsync(new EmployeeHistory
            {
                EmployeeId = employee.EmployeeId,
                EmployeeName = employee.EmployeeName,
                EmployeeCode = employee.EmployeeCode,
                OfficeId = employee.OfficeId ?? 0,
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
                UpdateSeq = lastSeq == 0 ? 1 : lastSeq + 1
            });
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task ResignEmployee(ReqByCodeObj req)
        {
            try
            {
                var employee = await context.Employees
                    .FirstOrDefaultAsync(x => x.EmployeeCode == req.code);

                if (employee == null)
                    throw new Exception("Employee tidak ditemukan");

                employee.EmployeeStatus = CommonConstant.EMPLOYEE_STATUS_INACTIVE;
                employee.AssignedStatus = CommonConstant.ASSIGNED_STATUS_UNASSIGNED;
                employee.OfficeId = null;

                await repository.SaveChangesAsync();
                await InsertEmployeeHistory(employee);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"ResignEmployee failed: {ex.Message}", ex);
            }
        }
    } 
}