using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;

namespace AdIns.Template.BusinessService.TransactionService
{
	public class GuestTrService : BaseService, IGuestTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IGuestTrObjService iGuestTrObjService;

        public GuestTrService (TemplateContext _context, Func<BaseDbContext, IRepository> _repository, IHttpContextAccessor _iHttpContextAccessor, IGuestTrObjService _iGuestTrObjService): base(_iHttpContextAccessor)
        {
            this.context = _context;
            this.repository = _repository(context);
            this.iGuestTrObjService = _iGuestTrObjService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddGuest(ReqAddGuestObj request)
        {
            ReqGuestByGuestIdNoObj idNo = new ReqGuestByGuestIdNoObj()
            {
                IdNo = request.IdNo
            };
            Guest existingGuest = iGuestTrObjService.GetGuestByGuestIdNo(idNo).Result;
            if (existingGuest != null)
            {
                throw new Exception("Guest is already exist");
            }

            Guest newGuest = new Guest()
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
                City = request.City
            };

            try
            {
                await repository.AddAsync(newGuest);
                await repository.SaveChangesAsync();
            } catch (Exception e)
            {
                throw new Exception(e.InnerException.ToString() ?? e.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task UpdateGuest(ReqUpdateGuestObj request)
        {
            ReqGuestByGuestIdNoObj idNo = new ReqGuestByGuestIdNoObj()
            {
                IdNo = request.IdNo
            };
            Guest existingGuest = iGuestTrObjService.GetGuestByGuestIdNo(idNo).Result;
            if (existingGuest == null)
            {
                throw new Exception("Guest does not exist");
            }

            if (request.FullName != null) existingGuest.FullName = request.FullName;
            if (request.Email != null) existingGuest.Email = request.Email;
            if (request.Phone != null) existingGuest.Phone = request.Phone;
            existingGuest.IsVip = request.IsVip;
            if (request.Address != null) existingGuest.Address = request.Address;
            if (request.Zipcode != null) existingGuest.Zipcode = request.Zipcode;
            if (request.Kecamatan != null) existingGuest.Kecamatan = request.Kecamatan;
            if (request.Kelurahan != null) existingGuest.Kelurahan = request.Kelurahan;
            if (request.City != null) existingGuest.City = request.City;

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.InnerException.ToString() ?? e.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteGuest(ReqDeleteGuestObj request)
        {
            ReqGuestByGuestIdNoObj idNo = new ReqGuestByGuestIdNoObj()
            {
                IdNo = request.IdNo
            };
            Guest existingGuest = iGuestTrObjService.GetGuestByGuestIdNo(idNo).Result;
            if (existingGuest == null)
            {
                throw new Exception("Guest does not exist");
            }

            try
            {
                repository.Remove(existingGuest);
                await repository.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.InnerException.ToString() ?? e.Message);
            }
        }
    }
}

