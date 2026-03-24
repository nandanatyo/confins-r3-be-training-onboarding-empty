using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.EmployeeFamily;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.RefTaxScheme;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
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
        private readonly IRefFamilyRelationTrObService iRefFamilyRelationTrObService;
        private readonly IEmployeeTrObService iEmployeeTrObService;
        private readonly IRefTaxSchemeTrObService iRefTaxSchemeTrObService;

        public EmployeeTrService(IRefTaxSchemeTrObService iRefTaxSchemeTrObService,
            IRefFamilyRelationTrObService iRefFamilyRelationTrObService,
            IEmployeeTrObService iEmployeeTrObService,
            TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);

            this.iRefFamilyRelationTrObService = iRefFamilyRelationTrObService;
            this.iEmployeeTrObService = iEmployeeTrObService;
            this.iRefTaxSchemeTrObService = iRefTaxSchemeTrObService;
        }


        [Decorate(typeof(TransactionHandler))]

        public async Task AddEditEmployeeAndFamily(ReqAddEmployeeAndFamilyObj request)
        {
            if(request.ListEmployeeFamilyObj == null || !request.ListEmployeeFamilyObj.Any())
            {
                throw new Exception("Family cannot be empty");
            }

            //ReqByCodeObj reqByCode = new ReqByCodeObj() { Code = request.EmployeeCode };

            if (request.EmployeeId == 0)
            {



                Employee employee = await context.Employee.Where(x => x.KtpNo == request.KtpNo).FirstOrDefaultAsync();
                if (employee != null)
                {
                    throw new Exception("KTP No is invalid or it has been used.");
                }

                foreach (ReqEmployeeFamilyObj employeFamObj in request.ListEmployeeFamilyObj)
                {
                    ReqByIdObj reqById = new ReqByIdObj()
                    {
                        Id = employeFamObj.RefFamilyRelationId
                    };

                    RefFamilyRelation validateFamRelationId = await iRefFamilyRelationTrObService.GetRefFamilyRelationById(reqById);
                    if (validateFamRelationId == null)
                    {
                        throw new Exception("Family Relation ID Not found");
                    }
                }

                string employeeCode = await GenerateEmployeeCode();
                Employee newEmployee = new Employee()
                {
                    EmployeeCode = employeeCode,
                    EmployeeName = request.EmployeeName,
                    OfficeId = request.OfficeId,
                    KtpNo = request.KtpNo,
                    Gender = request.Gender.ToUpper(),
                    IsMarried = request.IsMarried,
                    JoinDt = request.JoinDt,
                    EmployeeAddress = request.EmployeeAddress,
                    EmployeePhoneNumber = request.EmployeePhoneNumber,
                    EmployeeStatus = request.EmployeeStatus,
                    ContractStatus = request.ContractStatus,
                    AssignedStatus = request.AssignedStatus,
                    RefZipcodeId = request.RefZipcodeId
                };

                List<ReqEmployeeFamilyObj> listFamily = request.ListEmployeeFamilyObj;
                newEmployee.EmployeeFamilys = new List<EmployeeFamily>();
                foreach (ReqEmployeeFamilyObj familyObj in listFamily)
                {
                    EmployeeFamily newEmployeeFamily = new EmployeeFamily()
                    {
                        EmployeeId = familyObj.EmployeeId,
                        RefFamilyRelationId = familyObj.RefFamilyRelationId,
                        FamilyName = familyObj.FamilyName,
                        FamilyPhoneNumber = familyObj.FamilyPhoneNumber,
                        FamilyAddress = familyObj.FamilyAddress
                    };

                    newEmployee.EmployeeFamilys.Add(newEmployeeFamily);
                }

                //AUTO ADD EMP_TAX_SCHEME BY CONTRACTSTATUS
                //check if contract status exist in ref_tax_scheme
                ReqByNameObj reqByName = new ReqByNameObj()
                {
                    Name = request.ContractStatus
                };
                ResListRefTaxSchemeObj validateContractStatus = await iRefTaxSchemeTrObService.GetRefTaxSchemeByContractStatus(reqByName);
                if(validateContractStatus == null)
                {
                    throw new Exception("Contract Status invalid. Please choose between Intern/Kontrak/Tetap");
                }
                newEmployee.EmpTaxSchemes = new List<EmpTaxScheme>();

                foreach(ResRefTaxSchemeObj item in validateContractStatus.RefTaxSchemeObjList)
                {
                    EmpTaxScheme newEmpTaxScheme = new EmpTaxScheme()
                    {
                        EmployeeId = request.EmployeeId,
                        EmpItemKey = item.ItemKey,
                        RefTaxSchemeId = item.RefTaxSchemeId
                    };

                    newEmployee.EmpTaxSchemes.Add(newEmpTaxScheme);
                }

                await repository.AddAsync(newEmployee);
           
            }
            else
            {
                Employee existingEmployee = await context.Employee.Where(x=>x.EmployeeId == request.EmployeeId).FirstOrDefaultAsync();
                if (existingEmployee == null) {
                    throw new Exception("Employee ID Not found");
                }

                if (existingEmployee.KtpNo != request.KtpNo) {
                    ReqByCodeObj reqByCode = new ReqByCodeObj()
                    {
                        Code = request.KtpNo
                    };

                    Employee duplicateKtpCheck = await context.Employee.Where(x=>x.KtpNo == request.KtpNo).FirstOrDefaultAsync();
                    if (duplicateKtpCheck != null || existingEmployee.EmployeeId != request.EmployeeId) {
                        throw new Exception("KTP NO must be unique");
                    }
                }
                
                existingEmployee.EmployeeName = request.EmployeeName;
                existingEmployee.OfficeId = request.OfficeId;
                existingEmployee.KtpNo = request.KtpNo;
                existingEmployee.Gender = request.Gender.ToUpper();
                existingEmployee.IsMarried = request.IsMarried;
                existingEmployee.JoinDt = request.JoinDt;
                existingEmployee.EmployeeAddress = request.EmployeeAddress;
                existingEmployee.EmployeePhoneNumber = request.EmployeePhoneNumber;
                existingEmployee.EmployeeStatus = request.EmployeeStatus;
                existingEmployee.ContractStatus = request.ContractStatus;
                existingEmployee.AssignedStatus = request.AssignedStatus;
                existingEmployee.RefZipcodeId = request.RefZipcodeId;

                /******************************************************************************/
                //Employee Family
                List<EmployeeFamily> oldFamilyList = await context.EmployeeFamily.Where(x=>x.EmployeeId == request.EmployeeId).ToListAsync();
                foreach(EmployeeFamily oldFamily in oldFamilyList)
                {
                    RefFamilyRelation refFamilyRelation = await context.RefFamilyRelation.Where(x=>x.RefFamilyRelationId == oldFamily.RefFamilyRelationId).FirstOrDefaultAsync();
                    if (refFamilyRelation == null)
                    {
                        throw new Exception("Family Relation ID is not found");
                    }
                }
                context.EmployeeFamily.RemoveRange(oldFamilyList);

                foreach (ReqEmployeeFamilyObj employeFamObj in request.ListEmployeeFamilyObj)
                {
                    ReqByIdObj reqById = new ReqByIdObj()
                    {
                        Id = employeFamObj.RefFamilyRelationId
                    };

                    RefFamilyRelation validateFamRelationId = await iRefFamilyRelationTrObService.GetRefFamilyRelationById(reqById);
                    if (validateFamRelationId == null)
                    {
                        throw new Exception("Family Relation ID Not found");
                    }
                }

                List<ReqEmployeeFamilyObj> listFamily = request.ListEmployeeFamilyObj;
                existingEmployee.EmployeeFamilys = new List<EmployeeFamily>();
                foreach (ReqEmployeeFamilyObj familyObj in listFamily)
                {
                    EmployeeFamily editEmployeeFamily = new EmployeeFamily()
                    {
                        EmployeeId = familyObj.EmployeeId,
                        RefFamilyRelationId = familyObj.RefFamilyRelationId,
                        FamilyName = familyObj.FamilyName,
                        FamilyPhoneNumber = familyObj.FamilyPhoneNumber,
                        FamilyAddress = familyObj.FamilyAddress
                    };

                    existingEmployee.EmployeeFamilys.Add(editEmployeeFamily);
                }

                /*********************************************************/
                //EMPLOYEE TAX SCHEME
                List<EmpTaxScheme> oldEmpTaxSchemeList = await context.EmpTaxScheme.Where(x => x.EmployeeId == request.EmployeeId).ToListAsync();
                foreach (EmpTaxScheme oldTaxScheme in oldEmpTaxSchemeList)
                {
                    RefTaxScheme refTaxScheme= await context.RefTaxScheme.Where(x => x.RefTaxSchemeId == oldTaxScheme.RefTaxSchemeId).FirstOrDefaultAsync();
                    if (refTaxScheme == null)
                    {
                        throw new Exception("Ref Tax Scheme ID is not found");
                    }
                }
                context.EmpTaxScheme.RemoveRange(oldEmpTaxSchemeList);

                //ADD NEW TAX SCHEME
                ReqByNameObj reqByName = new ReqByNameObj()
                {
                    Name = request.ContractStatus
                };
                ResListRefTaxSchemeObj validateContractStatus = await iRefTaxSchemeTrObService.GetRefTaxSchemeByContractStatus(reqByName);
                if (validateContractStatus == null)
                {
                    throw new Exception("Contract Status invalid. Please choose between Intern/Kontrak/Tetap");
                }

                existingEmployee.EmpTaxSchemes = new List<EmpTaxScheme>();
                foreach (ResRefTaxSchemeObj item in validateContractStatus.RefTaxSchemeObjList)
                {
                    EmpTaxScheme editEmpTaxScheme = new EmpTaxScheme()
                    {
                        EmployeeId = request.EmployeeId,
                        EmpItemKey = item.ItemKey,
                        RefTaxSchemeId = item.RefTaxSchemeId
                    };

                    existingEmployee.EmpTaxSchemes.Add(editEmpTaxScheme);
                }

            }

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }


        }




        public async Task<string> GenerateEmployeeCode()
        {
            string datePart = DateTime.Now.ToString("yyMMdd");
            string prefix = "EMP";

            MasterSequence ms = await context.MasterSequence
                .Where(x => x.MasterSeqCode == prefix)
                .FirstOrDefaultAsync();

            int currentSeq;

            if (ms == null)
            {
                currentSeq = 1;
                ms = new MasterSequence
                {
                    SequenceName = prefix,
                    SeqNo = currentSeq + 1, // Siapkan untuk order berikutnya
                    MasterSeqCode = prefix
                };
                await context.AddAsync(ms);
            }
            else
            {
                currentSeq = ms.SeqNo;
                ms.SeqNo += 1; // Gunakan += 1 agar tidak terjebak post-increment
            }

            // Menggunakan currentSeq agar OrderNo mulai dari angka saat ini
            string orderNo = $"{prefix}{datePart}{currentSeq:D4}";

            await repository.SaveChangesAsync(); // Pastikan save changes terpanggil
            return orderNo;
        }
    }
}
