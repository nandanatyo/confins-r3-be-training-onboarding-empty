using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Reference;
using AdIns.Template.DTO.Response.TaxScheme;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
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
        private readonly IRefTaxSchemeTrObService iRefTaxSchemeTrObService;
        private readonly IRefZipcodeTrObService iRefZipcodeTrObService;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;
        private readonly NewWorkflowService iNewWorkflowService;

        // 2. Inject lewat constructor
        public EmployeeTrService(TemplateContext context,
          IHttpContextAccessor iHttpContextAccessor,
          Func<BaseDbContext, IRepository> repository,
          IRefTaxSchemeTrObService iRefTaxSchemeTrObService,
          IRefZipcodeTrObService iRefZipcodeTrObService,
          IIntegrationService iIntegrationService,
          IConfiguration iConfiguration,
          NewWorkflowService iNewWorkflowService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefTaxSchemeTrObService = iRefTaxSchemeTrObService;
            this.iRefZipcodeTrObService = iRefZipcodeTrObService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
            this.iNewWorkflowService = iNewWorkflowService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditEmployee(ReqAddEditEmployeeObj request)
        {
            bool isNewEmployee = false;
            // 1. Validasi Zipcode
            ReqByCodeObj reqZipcode = new ReqByCodeObj() { Code = request.Zipcode };
            ResZipcodeDetailObj zipcode = await iRefZipcodeTrObService.GetZipcodeByZipcode(reqZipcode);

            if (zipcode == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    new[] { $"Zipcode:{request.Zipcode}" });
            }

            try
            {
                Employee resultEmployee;

                // 2. Cek apakah ini Edit (ada EmployeeCode) atau Add Baru (kosong)
                Employee empEdit = null;
                if (!string.IsNullOrWhiteSpace(request.EmployeeCode))
                {
                    empEdit = await context.Employee
                        .Include(x => x.Employee_EmployeeFamily)
                        .Include(x => x.Employee_EmpTaxScheme)
                        .Where(x => x.EmployeeCode == request.EmployeeCode)
                        .FirstOrDefaultAsync();
                }

                if (empEdit == null)
                {
                    // ====================
                    // ADD NEW EMPLOYEE
                    // ====================
                    isNewEmployee = true;
                    // Validasi KTP
                    bool isKtpExist = await context.Employee.AnyAsync(x => x.KtpNo == request.KtpNo);
                    if (isKtpExist)
                    {
                        throw new AdInsCustomException(ExceptionConstant.DUPL_KTP);
                    }

                    Employee newEmp = new Employee()
                    {
                        EmployeeCode = await GenerateEmployeeCode(),
                        EmployeeName = request.EmployeeName,
                        KtpNo = request.KtpNo,
                        Gender = request.Gender,
                        IsMarried = request.IsMarried,
                        JoinDt = request.JoinDt,
                        EmployeePhoneNumber = request.EmployeePhoneNumber,
                        EmployeeAddress = request.EmployeeAddress,
                        RefZipcodeId = zipcode.RefZipcodeId,
                        ContractStatus = request.ContractStatus,

                        EmployeeStatus = CommonConstant.EMPLOYEE_STATUS_ACTIVE,
                        AssignedStatus = CommonConstant.ASSIGNED_STATUS_UNASSIGNED, 
                        OfficeId = null
                    };

                    // Insert Data Keluarga 
                    if (request.ListEmployeeFamily != null && request.ListEmployeeFamily.Any())
                    {
                        foreach (ReqEmployeeFamilyObj famReq in request.ListEmployeeFamily)
                        {
                            EmployeeFamily newFam = new EmployeeFamily()
                            {
                                FamilyName = famReq.FamilyName,
                                RefFamilyRelationId = famReq.RefFamilyRelationId,
                                FamilyAddress = famReq.FamilyAddress,
                                FamilyPhoneNumber = famReq.FamilyPhoneNumber
                            };
                            newEmp.Employee_EmployeeFamily.Add(newFam);
                        }
                    }

                    // ========================================================
                    // PANGGIL FUNCTION TrOb GetTaxSchemeByStatus (Untuk Add)
                    // ========================================================
                    ReqContractStatusObj reqTax = new ReqContractStatusObj()
                    {
                        Status = request.ContractStatus
                    };

                    ResListTaxSchemeObj resTax = await iRefTaxSchemeTrObService.GetTaxSchemeByStatus(reqTax);

                    if (resTax.ListTaxScheme != null && resTax.ListTaxScheme.Any())
                    {
                        foreach (ResTaxSchemeObj tax in resTax.ListTaxScheme)
                        {
                            EmpTaxScheme newTax = new EmpTaxScheme()
                            {
                                RefTaxSchemeId = tax.RefTaxSchemeId,
                                EmpItemKey = tax.ItemKey
                            };
                            newEmp.Employee_EmpTaxScheme.Add(newTax);
                        }
                    }

                    await repository.AddAsync(newEmp);
                    resultEmployee = newEmp;
                }
                else
                {
                    // ====================
                    // EDIT EMPLOYEE
                    // ====================

                    bool isKtpExist = await context.Employee.AnyAsync(x => x.KtpNo == request.KtpNo && x.EmployeeId != empEdit.EmployeeId);
                    if (isKtpExist)
                    {
                        throw new AdInsCustomException(ExceptionConstant.DUPL_KTP);
                    }

                    empEdit.EmployeeName = request.EmployeeName;
                    empEdit.KtpNo = request.KtpNo;
                    empEdit.Gender = request.Gender;
                    empEdit.IsMarried = request.IsMarried;
                    empEdit.JoinDt = request.JoinDt;
                    empEdit.EmployeePhoneNumber = request.EmployeePhoneNumber;
                    empEdit.EmployeeAddress = request.EmployeeAddress;
                    empEdit.RefZipcodeId = zipcode.RefZipcodeId;

                    if (empEdit.Employee_EmployeeFamily.Any())
                    {
                        context.EmployeeFamily.RemoveRange(empEdit.Employee_EmployeeFamily);
                    }

                    if (request.ListEmployeeFamily != null && request.ListEmployeeFamily.Any())
                    {
                        foreach (ReqEmployeeFamilyObj famReq in request.ListEmployeeFamily)
                        {
                            EmployeeFamily newFam = new EmployeeFamily()
                            {
                                FamilyName = famReq.FamilyName,
                                RefFamilyRelationId = famReq.RefFamilyRelationId,
                                FamilyAddress = famReq.FamilyAddress,
                                FamilyPhoneNumber = famReq.FamilyPhoneNumber
                            };
                            empEdit.Employee_EmployeeFamily.Add(newFam);
                        }
                    }


                    if (empEdit.ContractStatus != request.ContractStatus)
                    {
                        empEdit.ContractStatus = request.ContractStatus;

                        if (empEdit.Employee_EmpTaxScheme.Any())
                        {
                            context.EmpTaxScheme.RemoveRange(empEdit.Employee_EmpTaxScheme);
                        }

                        // Panggil Functionnya lagi
                        ReqContractStatusObj reqTaxEdit = new ReqContractStatusObj()
                        {
                            Status = request.ContractStatus
                        };

                        ResListTaxSchemeObj resTaxEdit = await iRefTaxSchemeTrObService.GetTaxSchemeByStatus(reqTaxEdit);

                        if (resTaxEdit.ListTaxScheme != null && resTaxEdit.ListTaxScheme.Any())
                        {
                            foreach (ResTaxSchemeObj tax in resTaxEdit.ListTaxScheme)
                            {
                                EmpTaxScheme newTax = new EmpTaxScheme()
                                {
                                    RefTaxSchemeId = tax.RefTaxSchemeId,
                                    EmpItemKey = tax.ItemKey
                                };
                                empEdit.Employee_EmpTaxScheme.Add(newTax);
                            }
                        }
                    }

                    resultEmployee = empEdit;
                }

                // masukin ke tabel employeeHistory
                // 1. Cari Sequence Terakhir buat Employee ini 

                int lastSequence = await context.EmployeeHistory
                    .Where(x => x.EmployeeCode == resultEmployee.EmployeeCode)
                    .MaxAsync(x => (int?)x.UpdateSeq) ?? 0; // klo null diset 0

                // 2. Tambah 1 dari sequence terakhir
                int nextUpdateSequence = lastSequence + 1;

                // 3. Mapping data ke tabel History
                EmployeeHistory historyLog = new EmployeeHistory()
                {
                    EmployeeHistory_Employee = resultEmployee,
                    EmployeeName = resultEmployee.EmployeeName,
                    EmployeeCode = resultEmployee.EmployeeCode,
                    OfficeId = resultEmployee.OfficeId,
                    KtpNo = resultEmployee.KtpNo,
                    IsMarried = resultEmployee.IsMarried, 
                    Gender = resultEmployee.Gender,
                    JoinDt = resultEmployee.JoinDt,
                    EmployeeAddress = resultEmployee.EmployeeAddress,
                    EmployeePhoneNumber = resultEmployee.EmployeePhoneNumber,
                    RefZipcodeId = resultEmployee.RefZipcodeId,
                    ContractStatus = resultEmployee.ContractStatus,
                    EmployeeStatus = resultEmployee.EmployeeStatus,
                    AssignedStatus = resultEmployee.AssignedStatus,
                    UpdateSeq = nextUpdateSequence
                };

                // 4. Masukin ke repository
                await repository.AddAsync(historyLog);

                await repository.SaveChangesAsync();

                if (isNewEmployee)
                {
                    ReqAddAttendanceObj reqAttendance = new ReqAddAttendanceObj
                    {
                        EmployeeCode = resultEmployee.EmployeeCode,
                        EmployeeName = request.EmployeeName
                    };

                    await AddAttendanceDirect(reqAttendance);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<string> GenerateEmployeeCode()
        {
            string todayDate = DateTime.Now.ToString("yyMMdd");
            string prefix = CommonConstant.EMPLOYEE_SEQ_PREFIX;

            MasterSequence ms = await context.MasterSequence
                .Where(x => x.MasterSeqCode == prefix)
                .FirstOrDefaultAsync();

            int nextSequenceNo;

            if (ms == null)
            {
                nextSequenceNo = 1;
                ms = new MasterSequence()
                {
                    SequenceName = CommonConstant.EMPLOYEE_SEQ_NAME,
                    SeqNo = nextSequenceNo,
                    MasterSeqCode = prefix
                };
                await repository.AddAsync(ms);
            }
            else
            {
                nextSequenceNo = ms.SeqNo;
            }

            string employeeCode = $"{prefix}{todayDate}{nextSequenceNo:D4}";

            ms.SeqNo = ms.SeqNo + 1;

            return employeeCode;
        }


        [Decorate(typeof(TransactionHandler))]
        public async Task ResignEmployeeByEmployeeCode(ReqByCodeObj request)
        {
            // 1. Tarik Data Employee
            Employee emp = await context.Employee
                .Where(x => x.EmployeeCode == request.Code)
                .FirstOrDefaultAsync();

            if (emp == null)
            {
                // Pake exception constant bawaan framework lu
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Employee Code: " + request.Code });
            }

            // 2. Update Status Sesuai Soal
            emp.EmployeeStatus = CommonConstant.EMPLOYEE_STATUS_INACTIVE;
            emp.AssignedStatus = CommonConstant.ASSIGNED_STATUS_UNASSIGNED;
            emp.OfficeId = null;


            // 3. CATET HISTORY
            int lastSequence = await context.EmployeeHistory
                .Where(x => x.EmployeeCode == emp.EmployeeCode)
                .MaxAsync(x => (int?)x.UpdateSeq) ?? 0;

            EmployeeHistory historyLog = new EmployeeHistory()
            {
                EmployeeHistory_Employee = emp,
                EmployeeName = emp.EmployeeName,
                EmployeeCode = emp.EmployeeCode,
                OfficeId = emp.OfficeId,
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
                UpdateSeq = lastSequence + 1
            };

            await repository.AddAsync(historyLog);

            // 4. SAVE CHANGES
            await repository.SaveChangesAsync();

            try { 
                // Camunda
                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();

                // Pake emp.EmployeeCode yang udah ditarik dari DB lu
                WorkflowParameter.Add("EmployeeCode", emp.EmployeeCode);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "Resign_Employee_RichardChrysander", // Sesuai ID Camunda Modeler lu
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
                // Kalau Camunda ngambek, lempar error spesifik ini biar nge-trigger Rollback DB
                throw new AdInsCustomException(ExceptionConstant.RESIGN_CAMUNDA_FAIL, new[] { ex.Message });
            }
        }

        public async Task AddAttendanceDirect(ReqAddAttendanceObj request)
        {
            // mapping payload ke object 
            ReqAddAttendanceObj attendanceData = new ReqAddAttendanceObj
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