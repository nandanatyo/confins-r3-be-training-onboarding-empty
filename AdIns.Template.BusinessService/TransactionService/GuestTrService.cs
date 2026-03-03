using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace AdIns.Template.BusinessService.TransactionService
{
    public class GuestTrService : BaseService, IGuestTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IGuestTrObService iGuestTrObService;

        public GuestTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IGuestTrObService iGuestTrObService
            ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iGuestTrObService = iGuestTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddGuest(ReqAddGuestObj req)
        {
            //  Validasi ID_NO
            Guest guestByIdNo = iGuestTrObService.GetGuestByIdNo(req.IdNo).Result;
            if(guestByIdNo != null)
            {
                throw new Exception("AddGuest ERROR sudah exist IdNo: " + req.IdNo);
            }

            Guest newGuest = new Guest()
            {
                FullName = req.FullName,
                Email = req.Email,
                IdNo = req.IdNo,
                Phone = req.Phone,
                IsVIP = req.IsVIP,
                Address = req.Address,
                Kecamatan = req.Kecamatan,
                Kelurahan = req.Kelurahan,
                City = req.City
            };

            try
            {
                await repository.AddAsync(newGuest);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditGuest(ReqEditGuestObj req)
        {
            //  Validasi ID_NO
            Guest guest = iGuestTrObService.GetGuestByIdNo(req.IdNo).Result;
            if (guest == null)
            {
                throw new Exception("EditGuest ERROR tidak exist IdNo: " + req.IdNo);
            }

            guest.FullName = req.FullName;
            guest.Email = req.Email;
            guest.Phone = req.Phone;
            guest.IsVIP = req.IsVIP;
            guest.Address = req.Address;
            guest.Kecamatan = req.Kecamatan;
            guest.Kelurahan = req.Kelurahan;
            guest.City = req.City;

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteGuest(ReqDeleteGuestObj req)
        {
            //  Validasi ID_NO
            Guest guest = iGuestTrObService.GetGuestByIdNo(req.IdNo).Result;
            if (guest == null)
            {
                throw new Exception("DeleteGuest ERROR tidak exist IdNo: " + req.IdNo);
            }

            try
            {
                repository.Remove(guest);
            }
            catch (Exception e)
            {
                throw new Exception(e.InnerException.ToString());
            }
        }
    }
}
