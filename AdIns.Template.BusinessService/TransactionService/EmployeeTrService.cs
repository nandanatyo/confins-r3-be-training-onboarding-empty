using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.EmployeeFamily;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.EmployeeFamily;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class EmployeeTrService : BaseService, IEmployeeTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IEmployeeTrObService iEmployeeTrObService;
        private readonly IRefTaxSchemeTrObService iRefTaxSchemeTrObService;
        private readonly IRefZipCodeTrObService iRefZipCodeTrObService;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;
        private readonly NewWorkflowService iNewWorkflowService;
        public EmployeeTrService(TemplateContext context,
            Func<BaseDbContext, IRepository> repository,
            IEmployeeTrObService iEmployeeTrObService,
            IRefTaxSchemeTrObService iRefTaxSchemeTrObService,
            IRefZipCodeTrObService iRefZipCodeTrObService,
            IIntegrationService iIntegrationService,
            IConfiguration iConfiguration,
            NewWorkflowService iNewWorkflowService,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iEmployeeTrObService = iEmployeeTrObService;
            this.iRefTaxSchemeTrObService = iRefTaxSchemeTrObService;
            this.iRefZipCodeTrObService = iRefZipCodeTrObService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
            this.iNewWorkflowService = iNewWorkflowService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResEmployeeObj> AddEmployee(ReqAddEmployeeObj request)
        {
            ReqByKtpNoObj reqEmployeeByKtpNo = new(){ KtpNo = request.KtpNo };
            ReqByContractStatusObj reqByContractStatus = new() { ContractStatus = request.ContractStatus };

            Employee employee = await iEmployeeTrObService.GetEmployeeByKtpNo(reqEmployeeByKtpNo);

            if (employee != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_DUPL, new[] { $"Employee with this KTP Number" });
            }

            if(request.Families == null)
            {
                throw new AdInsCustomException(ExceptionConstant.REQ_FIELD_MISSING, new[] { "Employee families" });
            }

            string generatedEmployeeCode = await GenerateEmployeeCode();

            Employee newEmployee = new Employee()
            {
                EmployeeCode = generatedEmployeeCode,
                EmployeeName = request.EmployeeName,
                KtpNo = request.KtpNo,
                IsMarried = request.IsMarried,
                Gender = request.Gender,
                JoinDt = request.JoinDt,
                EmployeeAddress = request.EmployeeAddress,
                EmployeePhoneNumber = request.EmployeePhoneNumber,
                RefZipCodeId = request.RefZipCodeId,
                ContractStatus = request.ContractStatus,
                EmployeeStatus = "Active",
                AssignedStatus = "Unassigned",
                EmployeeFamilies = BuildFamilies(request.Families),
                EmpTaxSchemes = await BuildTaxSchemesAsync(reqByContractStatus)
            };

            newEmployee.EmployeeHistories.Add(BuildEmployeeHistory(newEmployee, 0));

            // TODO: RabbitMQ / Integration Engine stuff
            ReqAddAttendanceObj reqAddAttendance = new()
            {
                EmployeeNo = newEmployee.EmployeeCode,
                EmployeeName = newEmployee.EmployeeName
            };

            await iIntegrationService.SendToRabbitMqDirectForTrxLogging(
                CommonConstant.INTEGRATION_MAPPING_CODE_ADD_ATTENDANCE,
                iConfiguration[CommonConstant.ADD_ATTENDANCE_EXCHANGE_NAME], iConfiguration[CommonConstant.ADD_ATTENDANCE_ROUTE_KEY],
                new IntegrationRabbitMqHandlerObj()
                {
                    Payload = JsonConvert.SerializeObject(reqAddAttendance, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }),
                    IntegrationMapCode = CommonConstant.INTEGRATION_MAPPING_CODE_ADD_ATTENDANCE,
                    SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                    TrxNo = Guid.NewGuid().ToString()
                });

            try
            {
                await repository.AddAsync(newEmployee);
                await repository.SaveChangesAsync();
            } catch(Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }

            ReqByIdObj reqZipCodeById = new() { Id = newEmployee.RefZipCodeId };

            RefZipCode zipCode = await iRefZipCodeTrObService.GetZipCodeByRefZipCodeId(reqZipCodeById);

            return BuildEmployeeResponse(newEmployee, zipCode, request.Families);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResEmployeeObj> EditEmployee(ReqEditEmployeeObj request)
        {
            ReqByCodeObj reqByEmpCode = new(){ Code = request.EmployeeCode };

            Employee existingEmployee = await iEmployeeTrObService.GetEmployeeByEmployeeCode(reqByEmpCode);

            if(existingEmployee == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Employee" });
            }

            ReqByIdObj reqByEmpId = new(){ Id = existingEmployee.EmployeeId };

            ReqByIdObj reqZipCode = new(){ Id = request.RefZipCodeId };

            ReqByContractStatusObj reqByContractStatus = new(){ ContractStatus = request.ContractStatus };

            ReqByKtpNoObj reqByKtpNo = new() { KtpNo = request.KtpNo };


            if (existingEmployee.KtpNo != request.KtpNo)
            {
                Employee employeeWithSameKtp = await iEmployeeTrObService.GetEmployeeByKtpNo(reqByKtpNo);
                if(employeeWithSameKtp != null && employeeWithSameKtp.EmployeeCode != request.EmployeeCode)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_DUPL, new[] { "Employee with this KTP Number" });
                }
            }

            try
            {
                existingEmployee.EmployeeName = request.EmployeeName;
                existingEmployee.KtpNo = request.KtpNo;
                existingEmployee.IsMarried = request.IsMarried;
                existingEmployee.Gender = request.Gender;
                existingEmployee.JoinDt = request.JoinDt;
                existingEmployee.EmployeeAddress = request.EmployeeAddress;
                existingEmployee.EmployeePhoneNumber = request.EmployeePhoneNumber;
                existingEmployee.RefZipCodeId = request.RefZipCodeId;

                if (existingEmployee.ContractStatus != request.ContractStatus)
                {
                    existingEmployee.ContractStatus = request.ContractStatus;
                    List<EmpTaxScheme> oldTaxSchemes = await iEmployeeTrObService.GetTaxSchemesByEmployeeId(reqByEmpId);
                    context.EmpTaxScheme.RemoveRange(oldTaxSchemes);

                    List<EmpTaxScheme> newTaxSchemes = await BuildTaxSchemesAsync(reqByContractStatus, reqByEmpId);
                    context.EmpTaxScheme.AddRange(newTaxSchemes);
                }

                List<EmployeeFamily> oldFamilies = await iEmployeeTrObService.GetFamiliesByEmployeeId(reqByEmpId);
                context.EmployeeFamily.RemoveRange(oldFamilies);

                List<EmployeeFamily> newFamilies = BuildFamilies(request.Families, reqByEmpId);
                context.EmployeeFamily.AddRange(newFamilies);

                RefZipCode zipCodeData = await iRefZipCodeTrObService.GetZipCodeByRefZipCodeId(reqZipCode);
                int currentMaxSeq = await iEmployeeTrObService.GetMaxHistorySequenceByCode(reqByEmpCode);

                context.EmployeeHistory.Add(BuildEmployeeHistory(existingEmployee, currentMaxSeq));

                await repository.SaveChangesAsync();

                return BuildEmployeeResponse(existingEmployee, zipCodeData, request.Families);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task HandleEmployeeResign(ReqDeleteAttendanceObj reqDeleteAttendanceObj)
        {
            ReqByCodeObj reqEmployeeByCode = new() { Code = reqDeleteAttendanceObj.EmployeeNo };
            Employee existingEmployee = await iEmployeeTrObService.GetEmployeeByEmployeeCode(reqEmployeeByCode);

            if (existingEmployee == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Employee" });
            }

            try
            {
                existingEmployee.EmployeeStatus = "Inactive";
                existingEmployee.AssignedStatus = "Unassigned";
                existingEmployee.OfficeId = null;

                int currentMaxSeq = await iEmployeeTrObService.GetMaxHistorySequenceByCode(reqEmployeeByCode);

                context.EmployeeHistory.Add(BuildEmployeeHistory(existingEmployee, currentMaxSeq));

                await repository.SaveChangesAsync();

                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
                WorkflowParameter.Add("employeeNo", reqDeleteAttendanceObj.EmployeeNo);

                CreateInstanceModel createInstanceModel = new()
                {
                    ProcessKey = "Exam_dhitan",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkflowParameter
                };

                await iNewWorkflowService.CreateWorkflow(createInstanceModel);

            } catch(Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        private async Task<List<EmpTaxScheme>> BuildTaxSchemesAsync(ReqByContractStatusObj reqByContractStatus, ReqByIdObj reqEmployeeId = null)
        {
            List<RefTaxScheme> refTaxSchemes = await iRefTaxSchemeTrObService.GetTaxSchemesByContractStatus(reqByContractStatus);

            long empId = reqEmployeeId?.Id ?? 0;

            return refTaxSchemes.Select(tax => new EmpTaxScheme
            {
                EmployeeId = empId,
                RefTaxSchemeId = tax.RefTaxSchemeId,
                EmpItemKey = tax.ItemKey
            }).ToList();
        }

        private List<EmployeeFamily> BuildFamilies(List<ReqAddEmployeeFamilyObj> familyDtos, ReqByIdObj reqEmployeeId = null)
        {
            if (familyDtos == null || !familyDtos.Any())
            {
                return new List<EmployeeFamily>();
            }

            long empId = reqEmployeeId?.Id ?? 0;

            return familyDtos.Select(f => new EmployeeFamily
            {
                EmployeeId = empId,
                FamilyName = f.FamilyName,
                FamilyAddress = f.FamilyAddress,
                FamilyPhoneNumber = f.FamilyPhoneNumber,
                RefFamilyRelationId = f.RefFamilyRelationId
            }).ToList();
        }

        private EmployeeHistory BuildEmployeeHistory(Employee emp, int currentMaxSeq)
        {
            return new EmployeeHistory
            {
                EmployeeId = emp.EmployeeId,
                EmployeeName = emp.EmployeeName,
                EmployeeCode = emp.EmployeeCode,
                OfficeId = emp?.OfficeId,
                KtpNo = emp.KtpNo,
                IsMarried = emp.IsMarried,
                Gender = emp.Gender,
                JoinDt = emp.JoinDt,
                EmployeeAddress = emp.EmployeeAddress,
                EmployeePhoneNumber = emp.EmployeePhoneNumber,
                RefZipCodeId = emp.RefZipCodeId,
                ContractStatus = emp.ContractStatus,
                EmployeeStatus = emp.EmployeeStatus,
                AssignedStatus = emp.AssignedStatus,
                UpdateSeq = currentMaxSeq + 1
            };
        }

        private ResEmployeeObj BuildEmployeeResponse(Employee emp, RefZipCode zip, List<ReqAddEmployeeFamilyObj> familyRequest)
        {
            return new ResEmployeeObj
            {
                EmployeeCode = emp.EmployeeCode,
                EmployeeName = emp.EmployeeName,
                KtpNo = emp.KtpNo,
                IsMarried = emp.IsMarried,
                Gender = emp.Gender,
                JoinDt = emp.JoinDt,
                EmployeeAddress = emp.EmployeeAddress,
                EmployeePhoneNumber = emp.EmployeePhoneNumber,
                ContractStatus = emp.ContractStatus,
                RefZipCodeId = emp.RefZipCodeId,
                ZipCode = zip?.ZipCode,
                Kecamatan = zip?.Kecamatan,
                Kelurahan = zip?.Kelurahan,
                Kota = zip?.Kota,
                EmployeeStatus = emp.EmployeeStatus,
                AssignedStatus= emp.AssignedStatus,
                Families = familyRequest?.Select(f => new ResEmployeeFamilyObj
                {
                    FamilyName = f.FamilyName,
                    RefFamilyRelationId = f.RefFamilyRelationId,
                    FamilyAddress = f.FamilyAddress,
                    FamilyPhoneNumber = f.FamilyPhoneNumber,
                }).ToList() ?? new List<ResEmployeeFamilyObj>()
            };
        }

        private async Task<string> GenerateEmployeeCode()
        {
            string datePart = DateTime.Now.ToString("yyMMdd");
            string prefix = $"EMP";

            MasterSequence ms = await context.MasterSequence
                .Where(x => x.MasterSeqCode == prefix)
                .FirstOrDefaultAsync();

            int nextSequenceNo;
            if (ms == null)
            {
                nextSequenceNo = 1;
                ms = new MasterSequence
                {
                    SequenceName = prefix,
                    SeqNo = nextSequenceNo,
                    MasterSeqCode = prefix
                };
                await context.AddAsync(ms);
            }
            else
            {
                nextSequenceNo = ms.SeqNo;
            }
            string orderNo = $"{prefix}{datePart}{nextSequenceNo:D4}";
            ms.SeqNo++;
            await repository.SaveChangesAsync();
            return orderNo;
        }
    }
}
