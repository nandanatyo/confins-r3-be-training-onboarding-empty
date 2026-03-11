using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DTO.General;
using AdIns.Service.QueryService;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request;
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
    public class GuestTrService : BaseService, IGuestTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IGuestTrObService iGuestTrObService;
        private readonly IReservationTrObService iReservationTrObService;

        public GuestTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository,
            IHttpContextAccessor ContextAncessor, IGuestTrObService iGuestTrObService, IReservationTrObService iReservationTrObService)
            : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iGuestTrObService = iGuestTrObService;
            this.iReservationTrObService = iReservationTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Guest> AddGuest(ReqAddGuestObj request)
        {
            if (request == null)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] {"Request is empty"});
            }
            ReqByNumberObj reqIdNo = new()
            {
                Number = request.IdNo
            };
            Guest guest = await iGuestTrObService.GetGuestByIdNo(reqIdNo);
            if(guest != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_CODE, new[] {"Guest code duplicate"});
            }
            Guest newGuest = new()
            {
                FullName = request.FullName,
                Email = request.Email,
                IdNo = request.IdNo,
                Phone = request.Phone,
                IsVip = request.IsVip,
                Address = request.Address,
                ZipCode = request.Zipcode,
                Kecamatan = request.Kecamatan,
                Kelurahan = request.Kelurahan,
                City = request.City
            };
            try
            {
                await repository.AddAsync(newGuest);
                await repository.SaveChangesAsync();
                return newGuest;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditGuest(ReqEditGuestObj request)
        {
            if (request == null)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Request is empty" });
            }
            ReqByNumberObj reqIdNo = new()
            {
                Number = request.IdNo
            };
            Guest guest = await iGuestTrObService.GetGuestByIdNo(reqIdNo);
            if (guest == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Guest not found" });
            }
            guest.FullName = string.IsNullOrWhiteSpace(request.FullName) ? guest.FullName : request.FullName;
            guest.Email = string.IsNullOrWhiteSpace(request.Email) ? guest.Email : request.Email;
            guest.Phone = string.IsNullOrWhiteSpace(request.Phone) ? guest.Phone : request.Phone;
            guest.Address = string.IsNullOrWhiteSpace(request.Address) ? guest.Address : request.Address;
            guest.ZipCode = string.IsNullOrWhiteSpace(request.Zipcode) ? guest.ZipCode : request.Zipcode;
            guest.Kecamatan = string.IsNullOrWhiteSpace(request.Kecamatan) ? guest.Kecamatan : request.Kecamatan;
            guest.Kelurahan = string.IsNullOrWhiteSpace(request.Kelurahan) ? guest.Kelurahan : request.Kelurahan;
            guest.City = string.IsNullOrWhiteSpace(request.City) ? guest.City : request.City;
            guest.IsVip = request.IsVip;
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
        public async Task DeleteGuest(ReqByIdObj request)
        {
            if (request == null)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Request is empty" });
            }
            Guest guest = await iGuestTrObService.GetGuestById(request);
            if (guest == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Guest not found" });
            }
            Reservation reservation = await iReservationTrObService.GetReservationByGuestId(request);
            if(reservation != null)
            {
                throw new AdInsCustomException(ExceptionConstant.CONFLICT, new[] { "Reservation exists, cannot delete guest" });
            }
            try
            {
                repository.Remove(guest);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}
