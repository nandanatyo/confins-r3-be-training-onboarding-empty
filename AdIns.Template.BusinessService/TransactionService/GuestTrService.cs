using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class GuestTrService: BaseService, IGuestTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IGuestTrObService iGuestTrObService;

        public GuestTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IGuestTrObService iGuestTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iGuestTrObService = iGuestTrObService;
        }

        [Decorate(typeof(TransactionHandler))]

        public async Task<Guest> AddGuest(ReqAddEditGuestObj req)
        {
            // validasi GuestID tdk boleh duplicate
            // gunakan TrOb untuk load guest by IdNo
            ReqByNameObj reqByName = new ReqByNameObj()
            {
                name = req.IdNo
            };
            // load existing guest
            Guest existingGuest = iGuestTrObService.GetGuestByIdNo(reqByName).Result;

            if (existingGuest != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_IDNO);
            }

            // pembuatan model baru

            Guest newGuest = new Guest()
            {
                FullName = req.FullName,
                Email = req.Email,
                IdNo = req.IdNo,
                Phone = req.Phone,
                IsVip = req.IsVip,
                Address = req.Address,
                Zipcode = req.Zipcode,
                Kecamatan = req.Kecamatan,
                Kelurahan = req.Kelurahan,
                City = req.City
            };
            try
            {
                await repository.AddAsync(newGuest);
                await repository.SaveChangesAsync();
                return newGuest;

            }
            catch (Exception ex)
            {

                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

        }

        public async Task<Guest> EditGuest(ReqAddEditGuestObj req)
        {
            // validasi GuestID tdk boleh duplicate
            // gunakan TrOb untuk load guest by IdNo
            ReqByNameObj reqByName = new ReqByNameObj()
            {
                name = req.IdNo
            };
            // load existing guest
            Guest existingGuest = iGuestTrObService.GetGuestByIdNo(reqByName).Result;

            if (existingGuest == null)
            {
                throw new AdInsCustomException(ExceptionConstant.ID_NOT_FOUND);
            }

            // pembuatan model baru
            existingGuest.FullName = req.FullName;
            existingGuest.Email = req.Email;
            existingGuest.IdNo = req.IdNo;
            existingGuest.Phone = req.Phone;
            existingGuest.IsVip = req.IsVip;
            existingGuest.Address = req.Address;
            existingGuest.Zipcode = req.Zipcode;
            existingGuest.Kecamatan = req.Kecamatan;
            existingGuest.Kelurahan = req.Kelurahan;
            existingGuest.City = req.City;
           
            try
            {
                
                await repository.SaveChangesAsync();
                return existingGuest;

            }
            catch (Exception ex)
            {

                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }

        public async Task<Guest> DeleteGuest(ReqAddEditGuestObj req)
        {
            // validasi GuestID tdk boleh duplicate
            // gunakan TrOb untuk load guest by IdNo
            ReqByNameObj reqByName = new ReqByNameObj()
            {
                name = req.IdNo
            };
            // load existing guest
            Guest existingGuest = iGuestTrObService.GetGuestByIdNo(reqByName).Result;

            if (existingGuest == null)
            {
                throw new AdInsCustomException(ExceptionConstant.ID_NOT_FOUND);
            }

            try
            {
                repository.Remove(existingGuest);
                await repository.SaveChangesAsync();
                return existingGuest;

            }
            catch (Exception ex)
            {

                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }

       
    }
}
