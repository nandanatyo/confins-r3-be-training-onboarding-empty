using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.DTO.Response.Office;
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
    public class OfficeTrService : BaseService, IOfficeTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IOfficeTrObService iOfficeTrObService;
        private readonly ITemplateGenericTrService iTemplateGenericTrService;
        public OfficeTrService(IOfficeTrObService iOfficeTrObService,
            ITemplateGenericTrService iTemplateGenericTrService,
            TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iOfficeTrObService = iOfficeTrObService;
            this.iTemplateGenericTrService = iTemplateGenericTrService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditOffice(ReqAddEditOfficeObj request)
        {

            Office office;
            List<ReqEmployeeIdObj> employeeIdList = request.EmployeeIds;
            //bool IsNotIntern = true;
            int nonInternEmployeesCount = 0;

            if (request.EmployeeIds == null || !request.EmployeeIds.Any())
            {
                throw new Exception("At least 1 Employee need to be assigned to an office");
            }

            if (string.IsNullOrEmpty(request.OfficeCode))
            {
                if (request.MainBranch == false)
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

                string prefixCode = CommonConstant.OFFICE_CODE_PREFIX;
                string officeCode = await iTemplateGenericTrService.GenerateOfficeCode(prefixCode);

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


                foreach (ReqEmployeeIdObj emp in employeeIdList)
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
                        //IsNotIntern = false;
                        nonInternEmployeesCount++;
                    }


                    checkEmployee.AssignedStatus = "Assigned";
                    checkEmployee.OfficeId = office.OfficeId;
                }
                if (nonInternEmployeesCount == 0)
                {
                    throw new Exception("Employees cannot be all interns");
                }
            }
            else
            {

                //VALIDASI OFFICE ID EXIST/NO
                office = await context.Office.Where(x => x.OfficeCode == request.OfficeCode).FirstOrDefaultAsync();


                if (office == null)
                {
                    throw new Exception("Office ID not found!");
                }

                //CHECK IF MAINBRANCH TRUE OR FALSE TO DETERMINE PARENT ID
                if (!request.MainBranch)
                {
                    if (request.OfficeParentId == null || request.OfficeParentId == 0)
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
                office.OfficeAddress = request.OfficeAddress.ToUpper();
                office.OfficePhoneNumber = request.OfficePhoneNumber;
                office.RefZipcodeId = request.RefZipcodeId;

                if (!request.MainBranch)
                {
                    office.OfficeParentId = request.OfficeParentId;
                }

                //EMPLOYEE WITH OFFICE ID
                List<Employee> existingEmployees = await context.Employee.Where(x => x.OfficeId == office.OfficeId).ToListAsync();
                //UNASSIGN STATUS OLD EMPLOYEE
                if (existingEmployees == null)
                {
                    throw new Exception("Employee ID not found");
                }

                foreach (Employee oldEmployee in existingEmployees)
                {
                    oldEmployee.AssignedStatus = "Unassigned";
                    oldEmployee.OfficeId = null;
                }

                foreach (ReqEmployeeIdObj newEmployee in employeeIdList)
                {
                    Employee checkEmployee = await context.Employee.Where(x => x.EmployeeId == newEmployee.EmployeeId).FirstOrDefaultAsync();
                    if (checkEmployee == null)
                    {
                        throw new Exception("Employee ID Not found");
                    }
                    if (checkEmployee.EmployeeStatus != "Active" || checkEmployee.AssignedStatus == "Assigned")
                    {
                        throw new Exception("Employee Status is Inactive OR Assigned Status is Assigned");
                    }

                    if (checkEmployee.ContractStatus != "Intern")
                    {
                        //IsNotIntern = false;
                        nonInternEmployeesCount++;
                    }

                    checkEmployee.AssignedStatus = "Assigned";
                    checkEmployee.OfficeId = office.OfficeId;
                }
                if (nonInternEmployeesCount == 0)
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
    }
}
