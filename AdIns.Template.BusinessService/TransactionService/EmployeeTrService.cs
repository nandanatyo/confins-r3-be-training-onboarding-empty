using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Req.Employee;
using AdIns.Template.DTO.Req.EmployeeFamily;
using AdIns.Template.DTO.Res.RefTaxScheme;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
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
        private readonly IEmployeeTrObService iEmployeeTrObService;
        private readonly IEmployeeHistoryTrObService iEmployeeHistoryTrObService;
        private readonly IRefTaxSchemeTrObService iRefTaxSchemeTrObService;
        private readonly IEmpTaxSchemeTrObService iEmpTaxSchemeTrObService;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;
        public EmployeeTrService(TemplateContext context,
            IHttpContextAccessor accessor,
            Func<BaseDbContext, IRepository> repository,
            IEmployeeTrObService iEmployeeTrObService,
            IRefTaxSchemeTrObService iRefTaxSchemeTrObService,
            IEmpTaxSchemeTrObService iEmpTaxSchemeTrObService,
            IEmployeeHistoryTrObService iEmployeeHistoryTrObService,
            IIntegrationService iIntegrationService,
            IConfiguration iConfiguration
        )
            : base(accessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iEmployeeTrObService = iEmployeeTrObService;
            this.iRefTaxSchemeTrObService = iRefTaxSchemeTrObService;
            this.iEmpTaxSchemeTrObService = iEmpTaxSchemeTrObService;
            this.iEmployeeHistoryTrObService = iEmployeeHistoryTrObService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Employee> AddEmployeeAndEmployeeFamily(ReqAddEmployeeAndListEmployeeFamilyObj req)
        {
            Employee existingEmployeeKtpNo = await iEmployeeTrObService.GetEmployeeByKtpNo(new ReqByCodeObj { Code = req.KtpNo });

            if (existingEmployeeKtpNo != null)
            {
                throw new Exception("KTP Number already exists");
            }

            string employeeCode = await GenerateEmployeeCode();

            Employee newEmployee = new Employee
            {
                EmployeeName = req.EmployeeName,
                EmployeeCode = employeeCode,
                KtpNo = req.KtpNo,
                IsMarried = req.IsMarried,
                Gender = req.Gender,
                JoinDt = req.JoinDt,
                EmployeeAddress = req.EmployeeAddress,
                EmployeePhoneNumber = req.EmployeePhoneNumber,
                RefZipCodeId = req.RefZipcodeId,
                ContractStatus = req.ContractStatus,
                EmployeeStatus = CommonConstant.ACTIVE,
                AssignedStatus = CommonConstant.UNASSIGNED,
            };

            List<ReqEmployeeFamilyObj> listReq = req.ListEmployeeFamily;

            if (listReq != null && listReq.Any())
            {
                foreach (ReqEmployeeFamilyObj fam in listReq)
                {
                    EmployeeFamily newFamily = new EmployeeFamily
                    {
                        FamilyName = fam.FamilyName,
                        RefFamilyRelationId = fam.RefFamilyRelationId,
                        FamilyAddress = fam.FamilyAddress,
                        FamilyPhoneNumber = fam.FamilyPhoneNumber,
                    };
                    newEmployee.EmployeeFamilies.Add(newFamily);
                }
            }

            ResListRefTaxSchemeObj taxSchemes = await iRefTaxSchemeTrObService.GetRefTaxSchemeByContractStatus
                (new ReqByStatusObj { Status = req.ContractStatus });

            if (taxSchemes != null && taxSchemes.ListRefTaxScheme.Any())
            {
                foreach (ResRefTaxSchemeObj tax in taxSchemes.ListRefTaxScheme)
                {
                    EmpTaxScheme empTax = new EmpTaxScheme
                    {
                        Employee = newEmployee,
                        RefTaxSchemeId = tax.RefTaxSchemeId,
                        EmpItemKey = tax.ItemKey
                    };
                    newEmployee.EmpTaxSchemes.Add(empTax);
                }
            }

            EmployeeHistory history = new EmployeeHistory
            {
                Employee = newEmployee,
                EmployeeName = newEmployee.EmployeeName,
                EmployeeCode = newEmployee.EmployeeCode,
                OfficeId = newEmployee.OfficeId,
                KtpNo = newEmployee.KtpNo,
                Gender = newEmployee.Gender,
                IsMarried = newEmployee.IsMarried,
                JoinDt = newEmployee.JoinDt,
                EmployeeAddress = newEmployee.EmployeeAddress,
                EmployeePhoneNumber = newEmployee.EmployeePhoneNumber,
                EmployeeStatus = newEmployee.EmployeeStatus,
                ContractStatus = newEmployee.ContractStatus,
                AssignedStatus = newEmployee.AssignedStatus,
                RefZipCodeId = newEmployee.RefZipCodeId,
                UpdateSeq = 1
            };

            newEmployee.EmployeeHistories.Add(history);

            try
            {
                await repository.AddAsync(newEmployee);
                await repository.SaveChangesAsync();


                ReqAddAttendance attendanceData = new ReqAddAttendance
                {
                    EmployeeNo = newEmployee.EmployeeCode,
                    EmployeeName = newEmployee.EmployeeName,
                };

                try
                {
                    await iIntegrationService.SendToRabbitMqDirectForTrxLogging(
                               CommonConstant.INTEGRATION_MAPPING_CODE_SEND_ADD_ATTENDANCE_DATA,
                                iConfiguration[CommonConstant.SEND_ADD_ATTENDANCE_DATA_EXCHANGE_NAME], iConfiguration[CommonConstant.SEND_ADD_ATTENDANCE_DATA_ROUTE_KEY],
                                new IntegrationRabbitMqHandlerObj()
                                {
                                    Payload = JsonConvert.SerializeObject(attendanceData, Formatting.None,
                                        new JsonSerializerSettings()
                                        {
                                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                                        }),
                                    IntegrationMapCode = CommonConstant.INTEGRATION_MAPPING_CODE_SEND_ADD_ATTENDANCE_DATA,
                                    SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                                    TrxNo = Guid.NewGuid().ToString()
                                });
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Failed to send attendance data");
                }

                return newEmployee;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Employee> EditEmployeeAndEmployeeFamily(ReqEditEmployeeAndListEmployeeFamilyObj req)
        {
            Employee existingEmployee = await iEmployeeTrObService.GetEmployeeByCode(
                new ReqByCodeObj { Code = req.EmployeeCode });

            if (existingEmployee == null)
                throw new Exception("Employee not found");

            Employee employeeWithSameKtp = await iEmployeeTrObService.GetEmployeeByKtpNo(
                new ReqByCodeObj { Code = req.KtpNo });

            if (employeeWithSameKtp != null && employeeWithSameKtp.EmployeeCode != req.EmployeeCode)
            {
                throw new Exception("KTP Number already exists");
            }

            string oldContractStatus = existingEmployee.ContractStatus;

            existingEmployee.EmployeeName = req.EmployeeName;
            existingEmployee.KtpNo = req.KtpNo;
            existingEmployee.IsMarried = req.IsMarried;
            existingEmployee.Gender = req.Gender;
            existingEmployee.JoinDt = req.JoinDt;
            existingEmployee.EmployeeAddress = req.EmployeeAddress;
            existingEmployee.EmployeePhoneNumber = req.EmployeePhoneNumber;
            existingEmployee.RefZipCodeId = req.RefZipcodeId;
            existingEmployee.ContractStatus = req.ContractStatus;

            if (existingEmployee.EmployeeFamilies != null && existingEmployee.EmployeeFamilies.Any())
            {
                repository.RemoveRange(existingEmployee.EmployeeFamilies.Cast<object>().ToList());
            }

            List<ReqEmployeeFamilyObj> listReq = req.ListEmployeeFamily;

            if (listReq != null && listReq.Any())
            {
                List<EmployeeFamily> newFamilies = new List<EmployeeFamily>();
                foreach (ReqEmployeeFamilyObj fam in req.ListEmployeeFamily)
                {
                    newFamilies.Add(new EmployeeFamily
                    {
                        EmployeeId = existingEmployee.EmployeeId,
                        FamilyName = fam.FamilyName,
                        RefFamilyRelationId = fam.RefFamilyRelationId,
                        FamilyAddress = fam.FamilyAddress,
                        FamilyPhoneNumber = fam.FamilyPhoneNumber
                    });
                }

                await repository.AddRangeAsync(newFamilies.Cast<object>().ToList());
            }

            if (oldContractStatus != req.ContractStatus)
            {
                List<EmpTaxScheme> existingTax = await iEmpTaxSchemeTrObService
                    .GetEmpTaxSchemeByEmployeeId(new ReqByIdObj { Id = existingEmployee.EmployeeId });

                if (existingTax != null && existingTax.Any())
                {
                    repository.RemoveRange(existingTax.Cast<object>().ToList());
                }

                ResListRefTaxSchemeObj taxSchemes = await iRefTaxSchemeTrObService
                    .GetRefTaxSchemeByContractStatus(new ReqByStatusObj { Status = req.ContractStatus });

                if (taxSchemes != null && taxSchemes.ListRefTaxScheme.Any())
                {
                    List<EmpTaxScheme> newTaxes = new List<EmpTaxScheme>();

                    foreach (var tax in taxSchemes.ListRefTaxScheme)
                    {
                        newTaxes.Add(new EmpTaxScheme
                        {
                            EmployeeId = existingEmployee.EmployeeId,
                            RefTaxSchemeId = tax.RefTaxSchemeId,
                            EmpItemKey = tax.ItemKey
                        });
                    }

                    await repository.AddRangeAsync(newTaxes.Cast<object>().ToList());
                }
            }

            int? lastSeq = await iEmployeeHistoryTrObService.GetLastUpdateSeq(new ReqByIdObj { Id = existingEmployee.EmployeeId });

            int nextSeq = (lastSeq ?? 0) + 1;

            EmployeeHistory history = new EmployeeHistory
            {
                Employee = existingEmployee,
                EmployeeName = existingEmployee.EmployeeName,
                EmployeeCode = existingEmployee.EmployeeCode,
                OfficeId = existingEmployee.OfficeId,
                KtpNo = existingEmployee.KtpNo,
                Gender = existingEmployee.Gender,
                IsMarried = existingEmployee.IsMarried,
                JoinDt = existingEmployee.JoinDt,
                EmployeeAddress = existingEmployee.EmployeeAddress,
                EmployeePhoneNumber = existingEmployee.EmployeePhoneNumber,
                EmployeeStatus = existingEmployee.EmployeeStatus,
                ContractStatus = existingEmployee.ContractStatus,
                AssignedStatus = existingEmployee.AssignedStatus,
                RefZipCodeId = existingEmployee.RefZipCodeId,
                UpdateSeq = nextSeq
            };

            await repository.AddAsync(history);

            try
            {
                await repository.SaveChangesAsync();
                return existingEmployee;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }

        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<string> GenerateEmployeeCode()
        {
            try
            {
                string prefix = CommonConstant.EMPLOYEE_PREFIX;
                string today = DateTime.Now.ToString("yyMMdd");

                MasterSequence ms = await context.MasterSequence
                    .FirstOrDefaultAsync(x => x.SequenceName == CommonConstant.EMPLOYEE_SEQUENCE_NAME);

                int nextSeq;

                if (ms == null)
                {
                    nextSeq = 1;

                    ms = new MasterSequence
                    {
                        SequenceName = CommonConstant.EMPLOYEE_SEQUENCE_NAME,
                        MasterSeqCode = today,
                        SeqNo = nextSeq
                    };

                    await repository.AddAsync(ms);
                }
                else
                {
                    if (ms.MasterSeqCode != today)
                    {
                        ms.MasterSeqCode = today;
                        ms.SeqNo = 1;
                        nextSeq = 1;
                    }
                    else
                    {
                        ms.SeqNo += 1;
                        nextSeq = ms.SeqNo;
                    }
                }

                await repository.SaveChangesAsync();

                return $"{prefix}{today}{nextSeq:D4}";
            }
            catch (Exception ex)
            {
                var inner = ex;
                while (inner.InnerException != null)
                    inner = inner.InnerException;

                throw new Exception($"[GenerateEmployeeCode ERROR] {inner.Message}", ex);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task ResignEmployee(string employeeCode)
        {
            Employee employee = await iEmployeeTrObService.GetEmployeeByCode(
                new ReqByCodeObj { Code = employeeCode });

            if (employee == null)
                throw new Exception("Employee not found");

            if (employee.EmployeeStatus == CommonConstant.INACTIVE)
                throw new Exception("Employee already resigned");

            employee.EmployeeStatus = CommonConstant.INACTIVE;
            employee.AssignedStatus = CommonConstant.UNASSIGNED;

            employee.OfficeId = null;

            int? lastSeq = await iEmployeeHistoryTrObService
                .GetLastUpdateSeq(new ReqByIdObj { Id = employee.EmployeeId });

            int nextSeq = (lastSeq ?? 0) + 1;

            EmployeeHistory history = new EmployeeHistory
            {
                Employee = employee,
                EmployeeName = employee.EmployeeName,
                EmployeeCode = employee.EmployeeCode,
                OfficeId = employee.OfficeId,
                KtpNo = employee.KtpNo,
                Gender = employee.Gender,
                IsMarried = employee.IsMarried,
                JoinDt = employee.JoinDt,
                EmployeeAddress = employee.EmployeeAddress,
                EmployeePhoneNumber = employee.EmployeePhoneNumber,
                EmployeeStatus = employee.EmployeeStatus,
                ContractStatus = employee.ContractStatus,
                AssignedStatus = employee.AssignedStatus,
                RefZipCodeId = employee.RefZipCodeId,
                UpdateSeq = nextSeq
            };

            await repository.AddAsync(history);

            await repository.SaveChangesAsync();
        }
    }
}
