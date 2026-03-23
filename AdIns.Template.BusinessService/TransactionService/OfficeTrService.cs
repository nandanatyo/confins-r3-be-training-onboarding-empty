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

            

            if (request.OfficeId == 0)
            {
                Office currentOffice = await context.Office.Where(x => x.OfficeCode == request.OfficeCode).FirstOrDefaultAsync();
                if (currentOffice != null)
                {
                    throw new Exception("Office Code already exists");
                }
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

                Office newOffice = new Office()
                {
                    OfficeCode = request.OfficeCode,
                    OfficeName = request.OfficeName,
                    MainBranch = request.MainBranch,
                    IsActive = request.IsActive,
                    OfficeAddress = request.OfficeAddress,
                    OfficePhoneNumber = request.OfficePhoneNumber,
                    RefZipcodeId = request.RefZipcodeId
                };

                if (!request.MainBranch)
                {
                    newOffice.OfficeParentId = request.OfficeParentId;
                }

                await repository.AddAsync(newOffice);
            }
            else
            {
                //VALIDASI OFFICE ID EXIST/NO
                Office existingOffice = await context.Office.Where(x=>x.OfficeId == request.OfficeId).FirstOrDefaultAsync();
                if (existingOffice == null)
                {
                    throw new Exception("Office ID not found!");
                }
                //VALIDASI OFFICE CODE TIDAK BOLEH SAMA
                if(existingOffice.OfficeCode != request.OfficeCode)
                {
                    ReqByCodeObj reqByCode = new ReqByCodeObj()
                    {
                        Code = request.OfficeCode
                    };
                    Office duplicateOfficeCodeCheck = await context.Office.Where(x=>x.OfficeCode == request.OfficeCode).FirstOrDefaultAsync();
                    if(duplicateOfficeCodeCheck != null || existingOffice.OfficeId != request.OfficeId)
                    {
                        throw new Exception("Office Code already exists!");
                    }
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

                existingOffice.OfficeCode = request.OfficeCode;
                existingOffice.OfficeName = request.OfficeName;
                existingOffice.MainBranch = request.MainBranch;
                existingOffice.IsActive = request.IsActive;
                existingOffice.OfficeAddress= request.OfficeAddress;
                existingOffice.OfficePhoneNumber = request.OfficePhoneNumber;
                existingOffice.RefZipcodeId = request.RefZipcodeId;

                if (!request.MainBranch)
                {
                    existingOffice.OfficeParentId = request.OfficeParentId;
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
