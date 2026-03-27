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
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.DTO.Response.Reference;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.Formula.Constant;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OfficeTrService: BaseService, IOfficeTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IRefZipcodeTrObService iRefZipcodeTrObService;

        public OfficeTrService(TemplateContext context,
         IHttpContextAccessor iHttpContextAccessor,
         Func<BaseDbContext, IRepository> repository,
         IRefZipcodeTrObService iRefZipcodeTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iRefZipcodeTrObService = iRefZipcodeTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditOffice(ReqAddEditOfficeObj request)
        {
            // 1. VALIDASI ZIPCODE 
            ReqByCodeObj reqZipcode = new ReqByCodeObj() { Code = request.Zipcode };
            ResZipcodeDetailObj zipcode = await iRefZipcodeTrObService.GetZipcodeByZipcode(reqZipcode);
            if (zipcode == null) throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"Zipcode:{request.Zipcode}" });


            // 2. AMBIL DATA KARYAWAN & VALIDASI RULES
            List<Employee> requestedEmployees = new List<Employee>();

            // Extract List EmployeeCode dari DTO
            if (request.ListEmployee != null && request.ListEmployee.Any())
            {
                List<string> empCodes = request.ListEmployee.Select(x => x.EmployeeCode).Distinct().ToList();

                requestedEmployees = await context.Employee
                    .Where(x => empCodes.Contains(x.EmployeeCode))
                    .ToListAsync();

                if (requestedEmployees.Count != empCodes.Count)
                {
                    // Ambil yang ketemu sama ngga
                    List<string> foundCodes = requestedEmployees.Select(x => x.EmployeeCode).ToList();
                    List<string> missingCodes = empCodes.Where(c => !foundCodes.Contains(c)).ToList();

                    // Lempar exception 
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                        new[] { $"Employee(s) not found: {string.Join(", ", missingCodes)}" });
                }

                // Rule 1: Karyawan harus Aktif
                if (requestedEmployees.Any(x => x.EmployeeStatus != CommonConstant.EMPLOYEE_STATUS_ACTIVE))
                {
                    throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_INACTIVE);
                }

                // Rule 2: Nggak boleh magang semua
                if (requestedEmployees.All(x => x.ContractStatus == CommonConstant.EMPLOYEE_CONTRACT_INTERN))
                {
                    throw new AdInsCustomException(ExceptionConstant.FULL_INTERN_OFFICE);
                }
            }


            // 3. LOGIC ADD / EDIT OFFICE
            Office offEdit = null;

            // Cek add/edit
            if (!string.IsNullOrWhiteSpace(request.OfficeCode))
            {
                offEdit = await context.Office
                    .Include(x => x.Office_Employee) 
                    .Where(x => x.OfficeCode == request.OfficeCode)
                    .FirstOrDefaultAsync();
            }

            if (offEdit == null)
            {
                // ---------------- ADD NEW OFFICE ----------------
                // Rule 3 (Add): Karyawan nggak boleh punya office lain
                if (requestedEmployees.Any(x => x.OfficeId != null))
                {
                    throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_OFFICE_EXISTS);
                }

                Office newOffice = new Office()
                {
                    OfficeCode = await GenerateOfficeCode(),
                    OfficeName = request.OfficeName.ToUpper(),
                    MainBranch = request.MainBranch,
                    OfficeParentId = request.MainBranch ? null : request.OfficeParentId,
                    IsActive = CommonConstant.OFFICE_ACTIVE,
                    OfficeAddress = request.OfficeAddress,
                    OfficePhoneNumber = request.OfficePhoneNumber,
                    RefZipcodeId = zipcode.RefZipcodeId
                };

                await repository.AddAsync(newOffice);

                // Biar dapet ID Office asli dari Database buat ditaruh di Employee History
                await repository.SaveChangesAsync();

                // Update Status Karyawan & Catet History
                foreach (Employee emp in requestedEmployees)
                {
                    emp.OfficeId = newOffice.OfficeId;
                    emp.AssignedStatus = CommonConstant.ASSIGNED_STATUS_ASSIGNED;

                    await InsertEmployeeHistory(emp); // Masukin ke History
                }
            }
            else
            {
                // ---------------- EDIT OFFICE ----------------
                // Rule 3 (Edit): Karyawan nggak boleh punya office lain KECUALI di office ini sendiri
                if (requestedEmployees.Any(x => x.OfficeId != null && x.OfficeId != offEdit.OfficeId))
                {
                    throw new AdInsCustomException(ExceptionConstant.EMPLOYEE_OFFICE_EXISTS);
                }

                offEdit.OfficeName = request.OfficeName.ToUpper();
                offEdit.MainBranch = request.MainBranch;
                offEdit.OfficeParentId = request.MainBranch ? null : request.OfficeParentId;
                offEdit.OfficeAddress = request.OfficeAddress;
                offEdit.OfficePhoneNumber = request.OfficePhoneNumber;
                offEdit.RefZipcodeId = zipcode.RefZipcodeId;

                // --- SINKRONISASI KARYAWAN ---

                // A. Cari Karyawan yang DIHAPUS (Ada di DB Lama, Nggak ada di Request Baru)
                List<Employee> removedEmployees = offEdit.Office_Employee
                    .Where(e => !requestedEmployees.Select(req => req.EmployeeCode).Contains(e.EmployeeCode))
                    .ToList();

                foreach (Employee removedEmp in removedEmployees)
                {
                    removedEmp.OfficeId = null; // Copot dari office
                    removedEmp.AssignedStatus = CommonConstant.ASSIGNED_STATUS_UNASSIGNED;

                    await InsertEmployeeHistory(removedEmp); // Masukin History pencopotan
                }

                // B. Cari Karyawan BARU (Ada di Request Baru, Nggak ada di DB Lama)
                List<string> existingEmpCodes = offEdit.Office_Employee.Select(e => e.EmployeeCode).ToList();
                List<Employee> newlyAddedEmployees = requestedEmployees
                    .Where(e => !existingEmpCodes.Contains(e.EmployeeCode))
                    .ToList();

                foreach (Employee newEmp in newlyAddedEmployees)
                {
                    newEmp.OfficeId = offEdit.OfficeId;
                    newEmp.AssignedStatus = CommonConstant.ASSIGNED_STATUS_ASSIGNED;

                    await InsertEmployeeHistory(newEmp); // Masukin History penambahan
                }
            }

            // Simpen Update Office + Update Karyawan + Semua List History-nya
            await repository.SaveChangesAsync();
        }

        public async Task<string> GenerateOfficeCode()
        {
            string todayDate = DateTime.Now.ToString("yyMMdd");
            string prefix = CommonConstant.OFFICE_SEQ_PREFIX;

            MasterSequence ms = await context.MasterSequence
                .Where(x => x.MasterSeqCode == prefix)
                .FirstOrDefaultAsync();

            int nextSequenceNo;

            if (ms == null)
            {
                nextSequenceNo = 1;
                ms = new MasterSequence()
                {
                    SequenceName = CommonConstant.OFFICE_SEQ_NAME,
                    SeqNo = nextSequenceNo,
                    MasterSeqCode = prefix
                };
                await repository.AddAsync(ms);
            }
            else
            {
                nextSequenceNo = ms.SeqNo;
                 
            }

            string officeCode = $"{prefix}{todayDate}{nextSequenceNo:D4}";
            ms.SeqNo += 1;
            return officeCode;
        }

        private async Task InsertEmployeeHistory(Employee emp)
        {
            int lastSequence = await context.EmployeeHistory
                .Where(x => x.EmployeeCode == emp.EmployeeCode)
                .MaxAsync(x => (int?)x.UpdateSeq) ?? 0;

            EmployeeHistory historyLog = new EmployeeHistory()
            {
                EmployeeId = emp.EmployeeId, 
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
        }
    }
}
