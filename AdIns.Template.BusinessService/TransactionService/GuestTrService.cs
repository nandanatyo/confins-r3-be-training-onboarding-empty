using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.Guest;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class GuestTrService : BaseService, IGuestTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IGuestTrObService iGuestTrObService;

        public GuestTrService(
            TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IGuestTrObService iGuestTrObService
        ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iGuestTrObService = iGuestTrObService;
        }

        public async Task<ResGuestObj> AddGuest(ReqAddGuestObj req)
        {
            
            var idExists = await iGuestTrObService.IdNoExists(
                new ReqByCodeObj { code = req.IdNo });

            if (idExists)
                throw new Exception("ID_NO already exists");

            var guest = new Guest
            {
                FullName = req.FullName,
                Email = req.Email,
                IdNo = req.IdNo,
                Phone = req.Phone,
                IsVip = req.IsVip,
                Address = req.Address,
                ZipCode = req.ZipCode,
                Kecamatan = req.Kecamatan,
                Kelurahan = req.Kelurahan,
                City = req.City,

                UsrCrt = "[No User]",
                UsrUpd = "[No User]",
                DtmCrt = DateTime.Now,
                DtmUpd = DateTime.Now,
                IntegrityValue = Guid.NewGuid().ToString()
            };

            try
            {
                await iGuestTrObService.Insert(guest);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }

            return new ResGuestObj
            {
                GuestId = guest.GuestId,
                FullName = guest.FullName,
                Email = guest.Email,
                IdNo = guest.IdNo,
                Phone = guest.Phone,
                IsVip = guest.IsVip,
                Address = guest.Address,
                ZipCode = guest.ZipCode,
                Kecamatan = guest.Kecamatan,
                Kelurahan = guest.Kelurahan,
                City = guest.City
            };
        }
        public async Task DeleteGuest(ReqByIdObj req)
        {
            var existing = await iGuestTrObService.GetById(req);

            if (existing == null)
                throw new Exception("Guest not found");

            try
            {
                await iGuestTrObService.Remove(existing);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        public async Task<ResGuestObj> UpdateGuest(ReqEditGuestObj req)
        {
            var existing = await iGuestTrObService.GetById(
                new ReqByIdObj { id = req.GuestId });

            if (existing == null)
                throw new Exception("Guest not found");

            var duplicate = await iGuestTrObService.IdNoExists(
                new ReqByCodeObj { code = req.IdNo },
                new ReqByIdObj { id = req.GuestId });

            if (duplicate)
                throw new Exception("ID_NO already exists");

            existing.FullName = req.FullName;
            existing.Email = req.Email;
            existing.IdNo = req.IdNo;
            existing.Phone = req.Phone;
            existing.IsVip = req.IsVip;
            existing.Address = req.Address;
            existing.ZipCode = req.ZipCode;
            existing.Kecamatan = req.Kecamatan;
            existing.Kelurahan = req.Kelurahan;
            existing.City = req.City;

            existing.UsrUpd = "[No User]";
            existing.DtmUpd = DateTime.Now;
            existing.IntegrityValue = Guid.NewGuid().ToString();

            try
            {
                await iGuestTrObService.Update(existing);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }

            return new ResGuestObj
            {
                GuestId = existing.GuestId,
                FullName = existing.FullName,
                Email = existing.Email,
                IdNo = existing.IdNo,
                Phone = existing.Phone,
                IsVip = existing.IsVip,
                Address = existing.Address,
                ZipCode = existing.ZipCode,
                Kecamatan = existing.Kecamatan,
                Kelurahan = existing.Kelurahan,
                City = existing.City
            };
        }

        public async Task<ResGuestObj> GetGuestById(ReqByIdObj req)
        {
            var result = await iGuestTrObService.GetGuestById(req.id);

            if (result == null)
            {
                throw new Exception("Guest not found");
            }
            return result;
        }

    }
}
