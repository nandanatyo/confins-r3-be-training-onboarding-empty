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
    public class GuestTrService : BaseService, IGuestTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IGuestTrObService iGuestTrObService;

        public GuestTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IGuestTrObService iGuestTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iGuestTrObService = iGuestTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddGuest(ReqAddGuestObj req)
        {
            ReqByIdNoObj reqGuestIdNo = new ReqByIdNoObj()
            {
                No = req.IdNo
            };

            ResGuestObj existGuest = iGuestTrObService.GetGuestByIdNo(reqGuestIdNo).Result;
            if (existGuest != null) 
            {
                throw new AdInsCustomException(ExceptionConstant.DUPLICATE_ID_NO,
                    new[] {"Guest with same ID NO already exist"});
            }

            Guest newGuest = new Guest();
            newGuest.FullName = req.FullName;
            newGuest.Email = req.Email;
            newGuest.IdNo = req.IdNo;
            newGuest.Phone = req.Phone;
            newGuest.IsVip = req.IsVip;
            newGuest    .Address = req.Address;
            newGuest.Zipcode = req.Zipcode;
            newGuest.Kecamatan = req.Kecamatan;
            newGuest.Kelurahan = req.Kelurahan;
            newGuest.City = req.City;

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
            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                id = req.GuestId
            };

            Guest currGuest = iGuestTrObService.GetGuestByCustId(reqByIdObj).Result;
            if (currGuest == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    new[] { "Guest is not found" });
            }

            if (currGuest.IdNo != req.IdNo)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    new[] { "Guest with same ID NO is not found" });
            }

            currGuest.FullName = req.FullName;
            currGuest.Email = req.Email;
            currGuest.IdNo = req.IdNo;
            currGuest.Phone = req.Phone;
            currGuest.IsVip = req.IsVip;
            currGuest.Address = req.Address;
            currGuest.Zipcode = req.Zipcode;
            currGuest.Kecamatan = req.Kecamatan;
            currGuest.Kelurahan = req.Kelurahan;
            currGuest.City = req.City;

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
            ReqByIdNoObj reqByIdNoObj = new ReqByIdNoObj()
            {
                No = req.IdNo
            };
            ResGuestObj res = iGuestTrObService.GetGuestByIdNo(reqByIdNoObj).Result;
            if (res != null) 
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    new[] { "Guest with same ID NO is not found" });
            }

            Guest currGuest = new Guest()
            {
                FullName = res.FullName,
                Email = res.Email,
                IdNo = res.IdNo,
                Phone = res.Phone,
                IsVip = res.IsVip,
                Address = res.Address,
                Zipcode = res.Zipcode,
                Kecamatan = res.Kecamatan,
                Kelurahan = res.Kelurahan,
                City = res.City
            };

            try
            {
                repository.Remove(currGuest);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditGuest(ReqAddEditGuestObj req)
        {
            Guest guest;

            // CEK apakah edit atau add
            if (req.GuestId != 0)
            {
                ReqByIdObj reqByIdObj = new ReqByIdObj()
                {
                    id = req.GuestId
                };
                // EDIT
                guest = iGuestTrObService.GetGuestByCustId(reqByIdObj).Result;

                if (guest == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                        new[] { "Guest is not found" });
                }

                // Cek duplicate ID No jika berubah
                if (guest.IdNo != req.IdNo)
                {
                    ReqByIdNoObj reqGuestIdNo = new ReqByIdNoObj()
                    {
                        No = req.IdNo
                    };

                    ResGuestObj existGuest = await iGuestTrObService.GetGuestByIdNo(reqGuestIdNo);

                    if (existGuest != null)
                    {
                        throw new AdInsCustomException(ExceptionConstant.DUPLICATE_ID_NO,
                            new[] { "Guest with same ID NO already exist" });
                    }
                }
            }
            else
            {
                // ADD
                ReqByIdNoObj reqGuestIdNo = new ReqByIdNoObj()
                {
                    No = req.IdNo
                };

                ResGuestObj existGuest = await iGuestTrObService.GetGuestByIdNo(reqGuestIdNo);

                if (existGuest != null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DUPLICATE_ID_NO,
                        new[] { "Guest with same ID NO already exist" });
                }

                guest = new Guest();
                await repository.AddAsync(guest);
            }

            // SET DATA (dipakai untuk ADD dan EDIT)
            guest.FullName = req.FullName;
            guest.Email = req.Email;
            guest.IdNo = req.IdNo;
            guest.Phone = req.Phone;
            guest.IsVip = req.IsVip;
            guest.Address = req.Address;
            guest.Zipcode = req.Zipcode;
            guest.Kecamatan = req.Kecamatan;
            guest.Kelurahan = req.Kelurahan;
            guest.City = req.City;

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.ToString());
            }
        }

        public async Task DeleteGuestByGuestId(ReqByIdObj req)
        {
            Guest currGuest = iGuestTrObService.GetGuestByCustId(req).Result;

            try
            {
                repository.Remove(currGuest);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}