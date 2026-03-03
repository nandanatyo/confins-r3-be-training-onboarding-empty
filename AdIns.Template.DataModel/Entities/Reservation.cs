using AdIns.DataModel;
using AdIns.Template.DataModel.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("RESERVATION")]
public class Reservation : BaseEntity
{
    public Reservation()
    {
        RoomServices = new HashSet<RoomService>();
    }

    [Key]
    [Column("RESERVATION_ID")]
    public long ReservationId { get; set; }

    [Required]
    [Column("RESERVATION_ID_NO")]
    [StringLength(13)]
    public string ReservationIdNo { get; set; }

    [Required]
    [Column("GUEST_ID")]
    public long GuestId { get; set; }

    [Required]
    [Column("ROOM_ID")]
    public long RoomId { get; set; }

    [Required]
    [Column("CHECK_IN_DT")]
    public DateTime CheckInDt { get; set; }

    [Column("CHECK_OUT_DT")]
    public DateTime CheckOutDt { get; set; }

    [Required]
    [Column("TOTAL_PRICE", TypeName = "decimal(17, 2)")]
    public decimal TotalPrice { get; set; }

    [ForeignKey(nameof(GuestId))]
    public virtual Guest Guest { get; set; }

    [ForeignKey(nameof(RoomId))]
    public virtual Room Room { get; set; }

    public virtual Payment Payment { get; set; }

    public virtual ICollection<RoomService> RoomServices { get; set; }
}