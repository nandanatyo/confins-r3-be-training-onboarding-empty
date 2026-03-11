using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.Guest;
using AdIns.Template.DTO.Response.Room;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using DocumentFormat.OpenXml.Wordprocessing;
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
        private readonly IReservationTrObService iReservationTrObService;
        public GuestTrService(TemplateContext context,
            IGuestTrObService iGuestTrObService,
            Func<BaseDbContext, IRepository> repository,
            IReservationTrObService iReservationTrObService,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iGuestTrObService = iGuestTrObService;
            this.iReservationTrObService = iReservationTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResGuestObj> AddGuest(ReqAddGuestObj request)
        {
            ReqByIdNoObj reqByIdNo = new ReqByIdNoObj()
            {
                IdNo = request.IdNo
            };

            Guest guest = await iGuestTrObService.GetGuestByIdNo(reqByIdNo);

            if(guest != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_IDNO);
            }

            var newGuest = new Guest()
            {
                FullName = request.FullName,
                Email = request.Email,
                IdNo = request.IdNo,
                Phone = request.Phone,
                IsVip = request.IsVip,
                Address = request.Address,
                ZipCode = request.ZipCode,
                Kecamatan = request.Kecamatan,
                Kelurahan = request.Kelurahan,
                City = request.City,
            };

            try
            {
                await repository.AddAsync(newGuest);
                await repository.SaveChangesAsync();
            } catch(Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

            return new ResGuestObj
            {
                GuestId = newGuest.GuestId,
                FullName = newGuest.FullName,
                Email = newGuest.Email,
                IdNo = newGuest.IdNo,
                Phone = newGuest.Phone,
                IsVip = newGuest.IsVip,
                Address = newGuest.Address,
                ZipCode = newGuest.ZipCode,
                Kecamatan = newGuest.Kecamatan,
                Kelurahan = newGuest.Kelurahan,
                City = newGuest.City,
            };
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResGuestObj> EditGuest(ReqEditGuestObj request)
        {
            ReqByIdNoObj reqByIdNo = new ReqByIdNoObj()
            {
                IdNo = request.IdNo
            };

            Guest existingGuest = await iGuestTrObService.GetGuestByIdNo(reqByIdNo);

            if(existingGuest == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            try
            {
                existingGuest.FullName = request.FullName;
                existingGuest.Email = request.Email;
                existingGuest.IdNo = request.IdNo;
                existingGuest.Phone = request.Phone;
                existingGuest.IsVip = request.IsVip;
                existingGuest.Address = request.Address;
                existingGuest.ZipCode = request.ZipCode;
                existingGuest.Kecamatan = request.Kecamatan;
                existingGuest.Kelurahan = request.Kelurahan;
                existingGuest.City = request.City;

                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

            return new ResGuestObj
            {
                GuestId = existingGuest.GuestId,
                FullName = existingGuest.FullName,
                Email = existingGuest.Email,
                IdNo = existingGuest.IdNo,
                Phone = existingGuest.Phone,
                IsVip = existingGuest.IsVip,
                Address = existingGuest.Address,
                ZipCode = existingGuest.ZipCode,
                Kecamatan = existingGuest.Kecamatan,
                Kelurahan = existingGuest.Kelurahan,
                City = existingGuest.City,
            };

        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResGuestObj> EditGuestById(ReqEditGuestObj request)
        {
            ReqByIdObj reqById = new ReqByIdObj()
            {
                Id = request.GuestId
            };

            Guest existingGuest = await iGuestTrObService.GetGuestByGuestId(reqById);

            if(existingGuest == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Guest not found!" });
            }

            try
            {
                existingGuest.FullName = request.FullName;
                existingGuest.Email = request.Email;
                existingGuest.IdNo = request.IdNo;
                existingGuest.Phone = request.Phone;
                existingGuest.IsVip = request.IsVip;
                existingGuest.Address = request.Address;
                existingGuest.ZipCode = request.ZipCode;
                existingGuest.Kecamatan = request.Kecamatan;
                existingGuest.Kelurahan = request.Kelurahan;
                existingGuest.City = request.City;

                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

            return new ResGuestObj
            {
                GuestId = existingGuest.GuestId,
                FullName = existingGuest.FullName,
                Email = existingGuest.Email,
                IdNo = existingGuest.IdNo,
                Phone = existingGuest.Phone,
                IsVip = existingGuest.IsVip,
                Address = existingGuest.Address,
                ZipCode = existingGuest.ZipCode,
                Kecamatan = existingGuest.Kecamatan,
                Kelurahan = existingGuest.Kelurahan,
                City = existingGuest.City,
            };

        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteGuest(ReqByIdNoObj request)
        {
            ReqByIdNoObj reqByIdNo = new ReqByIdNoObj()
            {
                IdNo = request.IdNo
            };

            Guest guest = await iGuestTrObService.GetGuestByIdNo(reqByIdNo);

            if(guest == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            try
            {
                repository.Remove(guest);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteGuestById(ReqByIdObj request)
        {
            ReqByIdObj reqById = new ReqByIdObj()
            {
                Id = request.Id
            };

            Guest guest = await iGuestTrObService.GetGuestByGuestId(reqById);

            if (guest == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Guest "});
            }

            Reservation reservation = await iReservationTrObService.GetReservationByGuestId(reqById);

            if(reservation != null)
            {
                throw new AdInsCustomException(ExceptionConstant.CONFLICT, new[] { "This Guest has an existing Reservation!" });
            }

            try
            {
                repository.Remove(guest);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }
    }
}
