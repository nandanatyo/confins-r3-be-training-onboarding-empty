using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.request.employee;
using AdIns.Template.DTO.request.employeefamily;
using AdIns.Template.DTO.request.general;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Ocsp;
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
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;
        private readonly NewWorkflowService iNewWorkflowService;

        public EmployeeTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository, IEmployeeTrObService iEmployeeTrObService,
            IIntegrationService iIntegrationService, IConfiguration iConfiguration,
            NewWorkflowService iNewWorkflowService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iEmployeeTrObService = iEmployeeTrObService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
            this.iNewWorkflowService = iNewWorkflowService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Employee> AddEditEmployee(ReqAddEditEmployeeObj req)
        {
            ReqByIdObj reqById = new ReqByIdObj()
            {
                id = req.EmployeeId
            };

            Employee existingEmployee = await iEmployeeTrObService.GetEmployeeByEmployeeId(reqById);

            // Validate KTP Number apakah di database sudah ada
            Employee existKtp = await context.Employee.Where
                (x => x.KtpNo == req.KtpNo
                && x.EmployeeId != req.EmployeeId)
                .FirstOrDefaultAsync();

            // Jika ada yang kembar akan throw error duplicate data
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
                    EmployeeStatus = CommonConstant.EMPLOYEE_ACTIVE,
                    AssignedStatus = CommonConstant.EMPLOYEED_UNASSIGNED,
                    EmployeeCode = await GenerateEmployeeCode()
                };
                // Add employee family dalam bentuk list
                List<ReqEmployeeFamily> listReq = req.ListEmployeeFamily;
                foreach (ReqEmployeeFamily family in listReq)
                {
                    EmployeeFamily newEmployeeFamily = new EmployeeFamily()
                    {
                        FamilyName = family.FamilyName,
                        RefFamilyRelationId = family.RefFamilyRelationId,
                        FamilyAddress = family.FamilyAddress,
                        FamilyPhoneNumber = family.FamilyPhoneNumber
                    };
                    addEmployee.Employee_EmployeeFamily.Add(newEmployeeFamily);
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

                // Delete semua list employee family
                var existingFamily = context.EmployeeFamily.Where(x => x.EmployeeId == req.EmployeeId).ToList();
                if (existingFamily.Any())
                {
                    context.EmployeeFamily.RemoveRange(existingFamily);
                }

                // Insert ulang list employee family
                List<ReqEmployeeFamily> listReq = req.ListEmployeeFamily;
                foreach (ReqEmployeeFamily family in listReq)
                {
                    EmployeeFamily newEmployeeFamily = new EmployeeFamily()
                    {
                        FamilyName = family.FamilyName,
                        RefFamilyRelationId = family.RefFamilyRelationId,
                        FamilyAddress = family.FamilyAddress,
                        FamilyPhoneNumber = family.FamilyPhoneNumber
                    };
                    existingEmployee.Employee_EmployeeFamily.Add(newEmployeeFamily);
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

        [Decorate(typeof(TransactionHandler))]
        public async Task ResignEmployee(ReqResignEmployeeObj req)
        {
            ReqByIdObj reqById = new ReqByIdObj()
            {
                id = req.EmployeeId
            };

            Employee existingEmployee = await iEmployeeTrObService.GetEmployeeByEmployeeId(reqById);

            if (existingEmployee == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            existingEmployee.EmployeeStatus = "Inactive";
            existingEmployee.AssignedStatus = "Unassigned";
            existingEmployee.OfficeId = null;

            int nextSeq = await GetNextUpdateSeq(existingEmployee.EmployeeId);
            await AddEmployeeHistory(existingEmployee, nextSeq);
            await repository.SaveChangesAsync();

            string EmployeeNo = existingEmployee.EmployeeCode;

            try
            {
                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();

                WorkflowParameter.Add("EmployeeNo", existingEmployee.EmployeeCode);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "DeleteAttendance_FelixStevanus",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkflowParameter
                };

                // Tembak jalanin workflow-nya
                await iNewWorkflowService.CreateWorkflow(createInstanceModel);
            }
            catch (Exception ex)
            {
                throw new AdInsCustomException(ExceptionConstant.RESIGN_CAMUNDA_FAIL, new[] { ex.Message });
            }
        }

        public async Task<string> GenerateEmployeeCode()
        {
            string todayDate = DateTime.Now.ToString("yyMMdd");
            string orderPrefix = "EMP";
            // Baca dari table mastersequence
            MasterSequence ms = await context.MasterSequence.Where(x => x.MasterSeqCode == orderPrefix).FirstOrDefaultAsync();
            int nextSequenceNo;
            if (ms == null)
            {
                // insert
                nextSequenceNo = 1;
                ms = new MasterSequence
                {
                    SequenceName = orderPrefix,
                    SeqNo = nextSequenceNo,
                    MasterSeqCode = orderPrefix
                };
                await context.AddAsync(ms);
            }
            else
            {
                // update
                nextSequenceNo = ms.SeqNo;
            }
            string EmployeeCode = $"{orderPrefix}{todayDate}{nextSequenceNo:D4}";
            ms.SeqNo = ms.SeqNo + 1;
            await repository.SaveChangesAsync();
            return EmployeeCode;
        }

        public async Task AddEmployeeHistory(Employee emp, int updateSeq)
        {
            ReqByIdObj reqById = new ReqByIdObj()
            {
                id = emp.EmployeeId
            };

            EmployeeHistory lastHistory = await iEmployeeTrObService.GetLastHistoryByEmployeeId(reqById);

            bool hasChanged = lastHistory == null ||
                lastHistory.EmployeeName != emp.EmployeeName ||
                lastHistory.OfficeId != emp.OfficeId ||
                lastHistory.KtpNo != emp.KtpNo ||
                lastHistory.IsMarried != emp.IsMarried ||
                lastHistory.Gender != emp.Gender ||
                lastHistory.JoinDt != emp.JoinDt ||
                lastHistory.EmployeeAddress != emp.EmployeeAddress ||
                lastHistory.EmployeePhoneNumber != emp.EmployeePhoneNumber ||
                lastHistory.RefZipcodeId != emp.RefZipcodeId ||
                lastHistory.ContractStatus != emp.ContractStatus ||
                lastHistory.EmployeeStatus != emp.EmployeeStatus ||
                lastHistory.AssignedStatus != emp.AssignedStatus;

            if (hasChanged)
            {
                EmployeeHistory history = new EmployeeHistory()
                {
                    EmployeeId = emp.EmployeeId,
                    EmployeeName = emp.EmployeeName,
                    EmployeeCode = emp.EmployeeCode,
                    OfficeId = (emp.OfficeId == 0) ? null : emp.OfficeId,
                    KtpNo = emp.KtpNo,
                    IsMarried = emp.IsMarried,
                    Gender = emp.Gender,
                    JoinDt = emp.JoinDt,
                    EmployeeAddress = emp.EmployeeAddress,
                    EmployeePhoneNumber = emp.EmployeePhoneNumber,
                    RefZipcodeId = emp.RefZipcodeId,
                    ContractStatus = emp.ContractStatus,
                    EmployeeStatus = emp.EmployeeStatus,
                    AssignedStatus = emp.AssignedStatus,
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
    }
}
