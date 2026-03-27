using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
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
        private readonly IRefZipcodeTrObService iRefZipcodeTrObService;
        private readonly IRefTaxSchemeTrObService iRefTaxSchemeTrObService;
        private readonly IRefFamilyRelationTrObService iRefFamilyRelationTrObService;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;

        public EmployeeTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IEmployeeTrObService iEmployeeTrObService, IRefZipcodeTrObService iRefZipcodeTrObService, IRefTaxSchemeTrObService iRefTaxSchemeTrObService, IRefFamilyRelationTrObService iRefFamilyRelationTrObService, IIntegrationService iIntegrationService, IConfiguration iConfiguration) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iEmployeeTrObService = iEmployeeTrObService;
            this.iRefZipcodeTrObService = iRefZipcodeTrObService;
            this.iRefTaxSchemeTrObService = iRefTaxSchemeTrObService;
            this.iRefFamilyRelationTrObService = iRefFamilyRelationTrObService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Employee> AddEmployee(ReqAddEmployeeObj req)
        {
            //Employee currentEmployee = await iEmployeeTrObService.GetEmployeeByName(new ReqByNameObj { Name = req.EmployeeName });
            //if (currentEmployee != null)
            //{
            //    throw new AdInsCustomException(ExceptionConstant.DUPL_EMPLOYEE_NAME, req.EmployeeName);
            //}

            Employee newEmployee = new Employee()
            {
                EmployeeName = req.EmployeeName,
                EmployeeCode = await GenerateEmployeeCode(),
                KtpNo = req.KtpNo,
                Gender = req.Gender,
                IsMarried = req.IsMarried,
                JoinDt = req.JoinDt,
                EmployeeAddress = req.EmployeeAddress,
                EmployeePhoneNumber = req.EmployeePhoneNumber,
                EmployeeStatus = CommonConstant.EMPLOYEE_STATUS_ACTIVE,
                AssignedStatus = CommonConstant.ASSIGNED_STATUS_UNASSIGNED
            };

            EmployeeHistory newEmployeeHistory = new EmployeeHistory()
            {
                EmployeeName = newEmployee.EmployeeName,
                EmployeeCode = newEmployee.EmployeeCode,
                KtpNo = newEmployee.KtpNo,
                Gender = newEmployee.Gender,
                IsMarried = newEmployee.IsMarried,
                JoinDt = newEmployee.JoinDt,
                EmployeeAddress = newEmployee.EmployeeAddress,
                EmployeePhoneNumber = newEmployee.EmployeePhoneNumber,
                EmployeeStatus = newEmployee.EmployeeStatus,
                AssignedStatus = newEmployee.AssignedStatus,
                UpdateSeq = 1
            };

            if (req.RefZipcodeId != 0)
            {
                RefZipcode refZipcode = await iRefZipcodeTrObService.GetRefZipcodeById(new ReqByIdObj { Id = req.RefZipcodeId });
                if (refZipcode == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.REF_ZIPCODE_NOT_FOUND);
                }
                newEmployee.RefZipcodeId = req.RefZipcodeId;
                newEmployeeHistory.RefZipcodeId = newEmployee.RefZipcodeId;
            }

            if (req.ContractStatus != null)
            {
                newEmployee.ContractStatus = req.ContractStatus;
                List<RefTaxScheme> refTaxSchemes = await iRefTaxSchemeTrObService.GetListRefTaxSchemeByName(new ReqByNameObj { Name = req.ContractStatus });
                if (refTaxSchemes == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.REF_TAX_SCHEME_NOT_FOUND);
                }

                foreach (var item in refTaxSchemes)
                {
                    EmpTaxScheme newEmpTaxScheme = new EmpTaxScheme()
                    {
                        EmpItemKey = item.ItemKey,
                        RefTaxSchemeId = item.RefTaxSchemeId
                    };
                    newEmployee.EmpTaxSchemes.Add(newEmpTaxScheme);
                }
            }

            if (req.EmployeeFamilies != null)
            {
                foreach (var item in req.EmployeeFamilies)
                {
                    if (item.RefFamilyRelationId != 0)
                    {
                        RefFamilyRelation refFamilyRelation = await iRefFamilyRelationTrObService.GetRefFamilyRelationById(new ReqByIdObj { Id = item.RefFamilyRelationId });
                        if (refFamilyRelation == null)
                        {
                            throw new AdInsCustomException(ExceptionConstant.REF_FAMILY_RELATION_NOT_FOUND);
                        }

                        EmployeeFamily newEmployeeFamily = new EmployeeFamily()
                        {
                            FamilyName = item.FamilyName,
                            RefFamilyRelationId = item.RefFamilyRelationId,
                            FamilyAddress = item.FamilyAddress,
                            FamilyPhoneNumber = item.FamilyPhoneNumber
                        };
                        newEmployee.Families.Add(newEmployeeFamily);
                    }
                }
            }

            newEmployee.EmployeeHistories.Add(newEmployeeHistory);

            try
            {
                await repository.AddAsync(newEmployee);
                await repository.SaveChangesAsync();

                await AddAttendance(new ReqAttendanceObj { EmployeeNo = newEmployee.EmployeeCode, EmployeeName = newEmployee.EmployeeName });
            }
            catch (Exception)
            {
                throw;
            }

            return newEmployee;
        }

        public async Task<Employee> UpdEmployee(ReqUpdEmployeeObj req)
        {
            Employee currentEmployee = await iEmployeeTrObService.GetEmployeeByCode(new ReqByCodeObj { Code = req.EmployeeCode });
            if (currentEmployee == null)
            {
                throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_NOT_FOUND);
            }
            currentEmployee.EmployeeName = req.EmployeeName;
            currentEmployee.KtpNo = req.KtpNo;
            currentEmployee.Gender = req.Gender;
            currentEmployee.IsMarried = req.IsMarried;
            currentEmployee.JoinDt = req.JoinDt;
            currentEmployee.EmployeeAddress = req.EmployeeAddress;
            currentEmployee.EmployeePhoneNumber = req.EmployeePhoneNumber;
            currentEmployee.EmployeeStatus = CommonConstant.EMPLOYEE_STATUS_ACTIVE;
            currentEmployee.AssignedStatus = CommonConstant.ASSIGNED_STATUS_UNASSIGNED;

            var updateSeq = await context.EmployeeHistory
                .Where(x => x.EmployeeId == currentEmployee.EmployeeId)
                .OrderByDescending(x => x.UpdateSeq)
                .Select(x => x.UpdateSeq)
                .FirstOrDefaultAsync();

            EmployeeHistory newEmployeeHistory = new EmployeeHistory()
            {
                EmployeeName = currentEmployee.EmployeeName,
                EmployeeCode = currentEmployee.EmployeeCode,
                KtpNo = currentEmployee.KtpNo,
                Gender = currentEmployee.Gender,
                IsMarried = currentEmployee.IsMarried,
                JoinDt = currentEmployee.JoinDt,
                EmployeeAddress = currentEmployee.EmployeeAddress,
                EmployeePhoneNumber = currentEmployee.EmployeePhoneNumber,
                EmployeeStatus = currentEmployee.EmployeeStatus,
                AssignedStatus = currentEmployee.AssignedStatus,
                UpdateSeq = updateSeq + 1
            };

            if (req.RefZipcodeId != 0)
            {
                RefZipcode refZipcode = await iRefZipcodeTrObService.GetRefZipcodeById(new ReqByIdObj { Id = req.RefZipcodeId });
                if (refZipcode == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.REF_ZIPCODE_NOT_FOUND);
                }
                currentEmployee.RefZipcodeId = req.RefZipcodeId;
                newEmployeeHistory.RefZipcodeId = currentEmployee.RefZipcodeId;
            }

            var empTaxScheme = context.EmpTaxScheme.Where(x => x.EmployeeId == currentEmployee.EmployeeId).ToList();
            context.RemoveRange(empTaxScheme);

            if (req.ContractStatus != null)
            {
                currentEmployee.ContractStatus = req.ContractStatus;
                newEmployeeHistory.ContractStatus = req.ContractStatus;
                List<RefTaxScheme> refTaxSchemes = await iRefTaxSchemeTrObService.GetListRefTaxSchemeByName(new ReqByNameObj { Name = req.ContractStatus });
                if (refTaxSchemes == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.REF_TAX_SCHEME_NOT_FOUND);
                }

                foreach (var item in refTaxSchemes)
                {
                    EmpTaxScheme newEmpTaxScheme = new EmpTaxScheme()
                    {
                        EmpItemKey = item.ItemKey,
                        RefTaxSchemeId = item.RefTaxSchemeId
                    };
                    currentEmployee.EmpTaxSchemes.Add(newEmpTaxScheme);
                }
            }

            var families = context.EmployeeFamily.Where(x => x.EmployeeId == currentEmployee.EmployeeId).ToList();
            context.RemoveRange(families);

            if (req.EmployeeFamilies != null)
            {
                foreach (var item in req.EmployeeFamilies)
                {
                    if (item.RefFamilyRelationId != 0)
                    {
                        RefFamilyRelation refFamilyRelation = await iRefFamilyRelationTrObService.GetRefFamilyRelationById(new ReqByIdObj { Id = item.RefFamilyRelationId });
                        if (refFamilyRelation == null)
                        {
                            throw new AdInsCustomException(ExceptionConstant.REF_FAMILY_RELATION_NOT_FOUND);
                        }

                        EmployeeFamily newEmployeeFamily = new EmployeeFamily()
                        {
                            FamilyName = item.FamilyName,
                            RefFamilyRelationId = item.RefFamilyRelationId,
                            FamilyAddress = item.FamilyAddress,
                            FamilyPhoneNumber = item.FamilyPhoneNumber
                        };
                        currentEmployee.Families.Add(newEmployeeFamily);
                    }
                }
            }

            currentEmployee.EmployeeHistories.Add(newEmployeeHistory);

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }

            return currentEmployee;
        }

        public async Task<Employee> ResignEmployee(ReqByCodeObj req)
        {
            Employee currentEmployee = await iEmployeeTrObService.GetEmployeeByCode(new ReqByCodeObj { Code = req.Code });
            if (currentEmployee == null)
            {
                throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_NOT_FOUND);
            }

            if(currentEmployee.OfficeId == null)
            {
                throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_NOT_ASSIGNED);
            }

            currentEmployee.EmployeeStatus = CommonConstant.EMPLOYEE_STATUS_INACTIVE;
            currentEmployee.AssignedStatus = CommonConstant.ASSIGNED_STATUS_UNASSIGNED;
            currentEmployee.ContractStatus = null;
            currentEmployee.OfficeId = null;

            var updateSeq = await context.EmployeeHistory
                .Where(x => x.EmployeeId == currentEmployee.EmployeeId)
                .OrderByDescending(x => x.UpdateSeq)
                .Select(x => x.UpdateSeq)
                .FirstOrDefaultAsync();

            EmployeeHistory newEmployeeHistory = new EmployeeHistory()
            {
                EmployeeName = currentEmployee.EmployeeName,
                EmployeeCode = currentEmployee.EmployeeCode,
                KtpNo = currentEmployee.KtpNo,
                Gender = currentEmployee.Gender,
                IsMarried = currentEmployee.IsMarried,
                JoinDt = currentEmployee.JoinDt,
                EmployeeAddress = currentEmployee.EmployeeAddress,
                EmployeePhoneNumber = currentEmployee.EmployeePhoneNumber,
                EmployeeStatus = currentEmployee.EmployeeStatus,
                AssignedStatus = currentEmployee.AssignedStatus,
                UpdateSeq = updateSeq + 1,
                RefZipcodeId = currentEmployee.RefZipcodeId,
                ContractStatus = currentEmployee.ContractStatus,

            };

            var empTaxScheme = context.EmpTaxScheme.Where(x => x.EmployeeId == currentEmployee.EmployeeId).ToList();
            context.RemoveRange(empTaxScheme);

            currentEmployee.EmployeeHistories.Add(newEmployeeHistory);

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }

            return currentEmployee;
        }

        public async Task<string> GenerateEmployeeCode()
        {
            string TodayDate = DateTime.Now.ToString("yyMMdd");
            string orderPrefix = "EMP";

            MasterSequence ms = await context.MasterSequence.Where(x => x.MasterSeqCode == orderPrefix).FirstOrDefaultAsync();

            int nextSequenceNo;
            if (ms == null)
            {
                nextSequenceNo = 1;
                ms = new MasterSequence
                {
                    SequenceName = orderPrefix,
                    SequenceNo = nextSequenceNo,
                    MasterSeqCode = orderPrefix
                };
                await context.AddAsync(ms);
            }
            else
            {
                nextSequenceNo = ms.SequenceNo;
            }

            string orderNo = $"{orderPrefix}{TodayDate}{nextSequenceNo:D4}";
            ms.SequenceNo = nextSequenceNo + 1;
            await repository.SaveChangesAsync();
            return orderNo;
        }

        public async Task AddAttendance(ReqAttendanceObj req)
        {
            ResAttendanceObj employeeData = new ResAttendanceObj

            {
                EmployeeNo = req.EmployeeNo,
                EmployeeName = req.EmployeeName
            };

            await iIntegrationService.SendToRabbitMqDirectForTrxLogging(
                CommonConstant.INTEGRATION_MAPPING_CODE_SEND_ADD_ATTENDANCE_DATA,
                iConfiguration[CommonConstant.SEND_ADD_ATTENDANCE_DATA_EXCHANGE_NAME], iConfiguration[CommonConstant.SEND_ADD_ATTENDANCE_DATA_ROUTE_KEY],
                new IntegrationRabbitMqHandlerObj()
                {
                    Payload = JsonConvert.SerializeObject(employeeData, Formatting.None,
                    new JsonSerializerSettings()
                    {
                        ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                    }),
                    IntegrationMapCode = CommonConstant.INTEGRATION_MAPPING_CODE_SEND_ADD_ATTENDANCE_DATA,
                    SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                    TrxNo = Guid.NewGuid().ToString()
                });

        }
    }
}
