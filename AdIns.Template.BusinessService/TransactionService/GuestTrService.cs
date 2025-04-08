using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Service.QueryService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.Guest;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Decor;
using Microsoft.AspNetCore.Http;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class GuestTrService : BaseService, IGuestTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IGuestTrObService iGuestTrObService;
        private readonly WorkflowService iWorkflowService;
        private readonly NewWorkflowService iNewWorkflowService;
        public GuestTrService(TemplateContext context, IGuestTrObService iGuestTrObService, Func<BaseDbContext, IRepository> repository, IHttpContextAccessor ContextAncessor, WorkflowService iWorkflowService, NewWorkflowService iNewWorkflowService) : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iGuestTrObService = iGuestTrObService;
            this.iWorkflowService = iWorkflowService;
            this.iNewWorkflowService = iNewWorkflowService;
        }


        [Decorate(typeof(TransactionHandler))]
        public async Task<Guest> AddNewGuest(ReqGuestObj request)
        {
            Guest guest = await iGuestTrObService.GetGuestByIdNo(new ReqGuestByIdNoObj
            {
                IdNo = request.IdNo
            });

            if (guest != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_NO);
            }

            Guest newGuest = new Guest
            {
                FullName = request.FullName,
                Email = request.Email,
                IdNo = request.IdNo,
                Phone = request.Phone,
                IsVip = request.IsVip,
                Address = request.Address,
                Zipcode = request.Zipcode,
                Kecamatan = request.Kecamatan,
                Kelurahan = request.Kelurahan,
                City = request.City,
            };

            await repository.AddAsync(newGuest);
            await repository.SaveChangesAsync();

            return newGuest;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditGuest(ReqGuestObj request)
        {

            ReqGuestByIdNoObj reqByIdNo = new ReqGuestByIdNoObj()
            {
                IdNo = request.IdNo
            };

            Guest existingGuest = iGuestTrObService.GetGuestByIdNo(reqByIdNo).Result;

            if (existingGuest == null)
            {
                string[] err = { "IdNo " + request.IdNo };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            existingGuest.FullName = request.FullName;
            existingGuest.Email = request.Email;
            existingGuest.Phone = request.Phone;
            existingGuest.IsVip = request.IsVip;
            existingGuest.Address = request.Address;
            existingGuest.Zipcode = request.Zipcode; 
            existingGuest.Kecamatan = request.Kecamatan;
            existingGuest.Kelurahan = request.Kelurahan;
            existingGuest.City = request.City;

            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteGuest(ReqByIdObj request)
        {
            Guest isExist = await iGuestTrObService.GetGuestById(request);

            if (isExist == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new string[] { "Id " + request.Id });
            }

            repository.Remove(isExist);
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResCheckGuestIdNumberObj> CheckGuestIdNumber(ReqGuestByIdNoObj req)
        {
            var response = new ResCheckGuestIdNumberObj();

            if (req.IdNo.Length != 16)
            {
                response.validationCheck = false;
            }
            else
            {
                response.validationCheck = true;
            }

            return response;
        }


    }
}
