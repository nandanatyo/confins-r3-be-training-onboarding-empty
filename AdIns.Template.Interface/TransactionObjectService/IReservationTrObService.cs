using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Request.Service;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.DataModel.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IReservationTrObService
    {
        Task<ResReservationObj> GetReservationById(ReqByIdObj req);
        Task<ResListReservationObj> GetAllReservations();
        Task<string> GenerateReservationNo();
        decimal CalculateRoomPrice(Room room, DateTime checkInDt, DateTime checkOutDt);
        decimal CalculateServicesPrice(List<ReqRoomServiceObj> services);
        void ValidateReservationRequest(ReqAddEditReservationObj request);
        void ValidateServiceDates(List<ReqRoomServiceObj> services, DateTime checkInDt, DateTime checkOutDt);
    }
}
