using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Req.Employee;
using AdIns.Template.DTO.Req.EmployeeFamily;
using AdIns.Template.DTO.Req.Generic;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class EmployeeTrService : BaseService, IEmployeeTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;
        private readonly NewWorkflowService iNewWorkflowService;

        public EmployeeTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IIntegrationService iIntegrationService,
            IConfiguration iConfiguration,
            NewWorkflowService iNewWorkflowService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
            this.iNewWorkflowService = iNewWorkflowService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Employee> AddEditEmployee(ReqAddEditEmployeeObj req)
        {
            Employee employee;
            bool isEdit = !string.IsNullOrEmpty(req.EmployeeCode);
            bool isNewEmployee = false;

            // Validate KTP uniqueness
            bool isKtpExist = await context.Employee
                .AnyAsync(x => x.KtpNo == req.KtpNo && x.EmployeeCode != req.EmployeeCode);

            if (isKtpExist)
                throw new AdInsCustomException(ExceptionConstant.DATA_EXIST);

            if (isEdit)
            { 
                employee = await context.Employee
                    .Include(x => x.EmployeeFamilies)
                    .Include(x => x.EmpTaxSchemes)
                    .FirstOrDefaultAsync(x => x.EmployeeCode == req.EmployeeCode);

                if (employee == null)
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);

                // Update employeenya
                employee.EmployeeName = req.EmployeeName;
                employee.OfficeId = req.OfficeId;
                employee.KtpNo = req.KtpNo;
                employee.Gender = req.Gender;
                employee.IsMarried = req.IsMarried;
                employee.JoinDt = req.JoinDt;
                employee.EmployeeAddress = req.EmployeeAddress;
                employee.EmployeePhoneNumber = req.EmployeePhoneNumber;
                employee.ContractStatus = req.ContractStatus;
                employee.RefZipcodeId = req.RefZipcodeId;

                // Hapus family
                if (employee.EmployeeFamilies.Any())
                    context.EmployeeFamily.RemoveRange(employee.EmployeeFamilies);
                if (employee.EmpTaxSchemes.Any())
                    context.EmpTaxScheme.RemoveRange(employee.EmpTaxSchemes);
            }
            else
            {
                isNewEmployee = true;
                // Add new employee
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
                    EmployeeStatus = "Active",
                    AssignedStatus = "Unassigned",
                    EmployeeFamilies = new List<EmployeeFamily>()
                };

                await repository.AddAsync(employee);
            }

            // Insert family records
            if (req.ListEmployeeFamilies?.ListEmployeeFamilyObj == null)
                throw new Exception("Family data required"); //pake ai ganti wkwkw

            foreach (ReqEmployeeFamilyObj fam in req.ListEmployeeFamilies.ListEmployeeFamilyObj)
            {
                employee.EmployeeFamilies.Add(new EmployeeFamily
                {
                    FamilyName = fam.FamilyName,
                    RefFamilyRelationId = fam.RefFamilyRelationId,
                    FamilyAdress = fam.FamilyAdress,
                    FamilyPhoneNumber = fam.FamilyPhoneNumber
                });
            }

            await repository.SaveChangesAsync();

            // Insert tax schemes based on ContractStatus -> ganti kalo misal dia ganti jangan add tapi hapus
            List<RefTaxScheme> taxSchemes = await context.RefTaxScheme
                .Where(x => x.ContractStatus == employee.ContractStatus)
                .ToListAsync();

            //Ini kalo ubah jadi fireverse yg pertama
            //List<RefTaxScheme> taxSchemes2 = await (from Ref in context.RefTaxScheme
            //                                        where Ref.ContractStatus == employee.ContractStatus
            //                                        select Ref).ToListAsync();

            foreach (RefTaxScheme tax in taxSchemes)
            {
                await repository.AddAsync(new EmpTaxScheme
                {
                    EmployeeId = employee.EmployeeId,
                    RefTaxSchemeId = tax.RefTaxSchemeId,
                    EmpItemKey = tax.ItemKey
                });
            }

            await repository.SaveChangesAsync();

            // Insert into EmployeeHistory
            int lastSequence = await context.EmployeeHistory
                .Where(x => x.EmployeeCode == employee.EmployeeCode)
                .OrderByDescending(x => x.UpdateSeq)
                .Select(x => x.UpdateSeq)
                .FirstOrDefaultAsync();

            bool isChanged = false;
            isChanged = employee.EmployeeName != req.EmployeeName || employee.OfficeId != req.OfficeId || employee.KtpNo != req.KtpNo || employee.Gender != req.Gender || employee.IsMarried != req.IsMarried || employee.JoinDt != req.JoinDt || employee.EmployeeAddress != req.EmployeeAddress || employee.EmployeePhoneNumber != req.EmployeePhoneNumber || employee.ContractStatus != req.ContractStatus || employee.RefZipcodeId != req.RefZipcodeId;


            EmployeeHistory history = new EmployeeHistory
            {
                EmployeeId = employee.EmployeeId,
                EmployeeName = employee.EmployeeName,
                EmployeeCode = employee.EmployeeCode,
                OfficeId = employee.OfficeId,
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
                UpdateSeq = lastSequence + 1
            };

            if (!isEdit || isChanged)
            {
                await repository.AddAsync(history);
                await repository.SaveChangesAsync();
            }

            if (isNewEmployee)
            {
                ReqAddAttendanceObj reqAttendance = new ReqAddAttendanceObj
                {
                    EmployeeCode = employee.EmployeeCode,
                    EmployeeName = employee.EmployeeName
                };

                await AddAttendanceDirect(reqAttendance);
            }

            return employee;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Employee> ResignEmployee(ReqByCodeObj req)
        {
            Employee employee = await context.Employee
                .FirstOrDefaultAsync(x => x.EmployeeCode == req.Code);

            if (employee == null)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);

            // update resign state
            employee.EmployeeStatus = "Inactive";
            employee.AssignedStatus = "Unassigned";
            employee.OfficeId = null;

            // save employee update first
            await repository.SaveChangesAsync();

            // get last history sequence
            int lastSequence = await context.EmployeeHistory
                .Where(x => x.EmployeeCode == employee.EmployeeCode)
                .OrderByDescending(x => x.UpdateSeq)
                .Select(x => x.UpdateSeq)
                .FirstOrDefaultAsync();

            // insert into history (same pattern as Edit)
            EmployeeHistory history = new EmployeeHistory
            {
                EmployeeId = employee.EmployeeId,
                EmployeeName = employee.EmployeeName,
                EmployeeCode = employee.EmployeeCode,
                OfficeId = employee.OfficeId,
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
                UpdateSeq = lastSequence + 1
            };

            await repository.AddAsync(history);
            await repository.SaveChangesAsync();

            try
            {
                // Camunda
                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();

                WorkflowParameter.Add("EmployeeCode", employee.EmployeeCode);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "Process_ResignEmployee_Jocelyn", 
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkflowParameter
                };

                await iNewWorkflowService.CreateWorkflow(createInstanceModel);
            }
            catch (Exception ex)
            {
                throw new AdInsCustomException(ExceptionConstant.CAMUNDA_ERROR);
            }

            return employee;
        }

        private async Task<string> GenerateEmployeeCode()
        {
            string prefix = "JAW";
            string datePart = DateTime.Now.ToString("yyMMdd");
            string sequenceName = $"{prefix}{datePart}";

            MasterSequence sequence = await context.MasterSequence
                .FirstOrDefaultAsync(x => x.SequenceName == sequenceName);

            if (sequence == null)
            {
                sequence = new MasterSequence
                {
                    MasterSeqCode = prefix,
                    SequenceName = sequenceName,
                    SeqNo = 1
                };

                await repository.AddAsync(sequence);
            }
            else
            {
                sequence.SeqNo += 1;
            }

            await repository.SaveChangesAsync();
            return $"{sequenceName}{sequence.SeqNo.ToString("D4")}";
        }

        public async Task AddAttendanceDirect(ReqAddAttendanceObj request)
        {
            // mapping payload ke object (biar clean & future-proof)
            var attendanceData = new
            {
                EmployeeCode = request.EmployeeCode,
                EmployeeName = request.EmployeeName
            };

            await iIntegrationService.SendToRabbitMqDirectForTrxLogging(
                iConfiguration[CommonConstant.ADD_ATTENDANCE_ROUTE_KEY],
                iConfiguration[CommonConstant.ADD_ATTENDANCE_EXCHANGE_NAME],
                iConfiguration[CommonConstant.ADD_ATTENDANCE_ROUTE_KEY],
                new IntegrationRabbitMqHandlerObj()
                {
                    Payload = JsonConvert.SerializeObject(attendanceData, Formatting.None,
                        new JsonSerializerSettings()
                        {
                            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                        }),
                    IntegrationMapCode = CommonConstant.INTEGRATION_MAPPING_CODE_ADD_ATTENDANCE,
                    SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                    TrxNo = Guid.NewGuid().ToString()
                });
        }
    }
}