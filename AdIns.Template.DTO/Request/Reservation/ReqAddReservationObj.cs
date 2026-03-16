using AdIns.Template.DTO.Request.Reservation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class ReqAddReservationObj
{
    [Required]
    public long GuestId { get; set; }

    [Required]
    public long RoomId { get; set; }

    [Required]
    public DateTime CheckInDt { get; set; }

    [Required]
    public DateTime CheckOutDt { get; set; }

    //[Required]
    public decimal TotalPrice { get; set; } 

    public List<ReqRoomServiceObj> Services { get; set; }
}