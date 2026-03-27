using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.DTO.Response.Office;
using AdIns.Template.DTO.Request.Employee;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class OfficeTrService : BaseService , IOfficeTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IOfficeTrObService iOfficeTrObService;
        public OfficeTrService(IOfficeTrObService iOfficeTrObService,
            TemplateContext context, 
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository) : base(iHttpContextAccessor) 
        {
            this.context = context;
            this.repository = repository(context);

            this.iOfficeTrObService = iOfficeTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditOffice(ReqAddEditOfficeObj request)
        {

            Office office;
            List<ReqEmployeeIdForOfficeObj> employeeIdList = request.EmployeeIds;
            bool IsNotIntern = true;

            if (request.EmployeeIds == null || !request.EmployeeIds.Any())
            {
                throw new Exception("At least 1 Employee need to be assigned to an office");
            }

            if (request.OfficeCode == null)
            {
                if (!request.MainBranch)
                {
                    if (request.OfficeParentId == null | request.OfficeParentId == 0)
                    {
                        throw new Exception("Office Parent ID cannot be null if MainBranch is true");
                    }

                    ReqByIdObj reqById = new ReqByIdObj()
                    {
                        Id = (long)request.OfficeParentId
                    };
                    //Jika hanya mainbranch, maka office parent id not necessarry
                    ResOfficeObj newParentOffice = await iOfficeTrObService.GetOfficeByOfficeId(reqById);
                    if (newParentOffice == null)
                    {
                        throw new Exception("Office ID not found!");
                    }

                }

                string officeCode = await GenerateOfficeCode();

                office = new Office()
                {
                    OfficeCode = officeCode,
                    OfficeName = request.OfficeName.ToUpper(),
                    MainBranch = request.MainBranch,
                    IsActive = request.IsActive,
                    OfficeAddress = request.OfficeAddress.ToUpper(),
                    OfficePhoneNumber = request.OfficePhoneNumber,
                    RefZipcodeId = request.RefZipcodeId
                };

                if (!request.MainBranch)
                {
                    office.OfficeParentId = request.OfficeParentId;
                }


                await repository.AddAsync(office);
                await repository.SaveChangesAsync();


                foreach (ReqEmployeeIdForOfficeObj emp in employeeIdList)
                {
                    Employee checkEmployee = await context.Employee.Where(x => x.EmployeeId == emp.EmployeeId).FirstOrDefaultAsync();
                    if (checkEmployee == null)
                    {
                        throw new Exception("Employee ID is not found");
                    }

                    if (checkEmployee.EmployeeStatus != "Active" || checkEmployee.AssignedStatus == "Assigned")
                    {
                        throw new Exception("Employee Status is Inactive OR Assigned Status is Assigned");
                    }

                    if (checkEmployee.ContractStatus != "Intern")
                    {
                        IsNotIntern = false;
                    }


                    checkEmployee.AssignedStatus = "Assigned";
                    checkEmployee.OfficeId = office.OfficeId;
                }
                    if (IsNotIntern)
                    {
                        throw new Exception("Employees cannot be all interns");
                    }
            }
            else
            {

                //VALIDASI OFFICE ID EXIST/NO
                office = await context.Office.Where(x=>x.OfficeCode == request.OfficeCode).FirstOrDefaultAsync();
                

                if (office == null)
                {
                    throw new Exception("Office ID not found!");
                }

                //CHECK IF MAINBRANCH TRUE OR FALSE TO DETERMINE PARENT ID
                if (!request.MainBranch)
                {
                    if(request.OfficeParentId == null || request.OfficeParentId == 0)
                    {
                        throw new Exception("Office Parent ID cannot be null if MainBranch is true");
                    }
                    ReqByIdObj reqByIdForParentId = new ReqByIdObj()
                    {
                        Id = (long)request.OfficeParentId
                    };
                    //Jika hanya mainbranch, maka office parent id not necessarry
                    ResOfficeObj editOfficeParentId = await iOfficeTrObService.GetOfficeByOfficeId(reqByIdForParentId);
                    if (editOfficeParentId == null)
                    {
                        throw new Exception("Office ID not found for Parent ID!");
                    }
                }

                office.OfficeCode = request.OfficeCode;
                office.OfficeName = request.OfficeName.ToUpper();
                office.MainBranch = request.MainBranch;
                office.IsActive = request.IsActive;
                office.OfficeAddress= request.OfficeAddress.ToUpper();
                office.OfficePhoneNumber = request.OfficePhoneNumber;
                office.RefZipcodeId = request.RefZipcodeId;

                if (!request.MainBranch)
                {
                    office.OfficeParentId = request.OfficeParentId;
                }

                //EMPLOYEE WITH OFFICE ID
                List<Employee> existingEmployees = await context.Employee.Where(x => x.OfficeId == office.OfficeId).ToListAsync();
                //UNASSIGN STATUS OLD EMPLOYEE
                if(existingEmployees == null)
                {
                    throw new Exception("Employee ID not found");
                }

                foreach(Employee oldEmployee in existingEmployees)
                {
                    oldEmployee.AssignedStatus = "Unassigned";
                    oldEmployee.OfficeId = null;
                }

                foreach(ReqEmployeeIdForOfficeObj newEmployee in employeeIdList)
                {
                    Employee checkEmployee = await context.Employee.Where(x => x.EmployeeId == newEmployee.EmployeeId).FirstOrDefaultAsync();
                    if(checkEmployee == null)
                    {
                        throw new Exception("Employee ID Not found");
                    }
                    if (checkEmployee.EmployeeStatus != "Active" || checkEmployee.AssignedStatus == "Assigned")
                    {
                        throw new Exception("Employee Status is Inactive OR Assigned Status is Assigned");
                    }

                    if (checkEmployee.ContractStatus != "Intern")
                    {
                        IsNotIntern = false;
                    }

                    checkEmployee.AssignedStatus = "Assigned";
                    checkEmployee.OfficeId = office.OfficeId;
                }
                if(IsNotIntern)
                {
                    throw new Exception("Employees cannot be all intern");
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

        public async Task<string> GenerateOfficeCode()
        {
            string datePart = DateTime.Now.ToString("yyMMdd");
            string prefix = "OFF";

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
