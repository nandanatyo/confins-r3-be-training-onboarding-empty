using AdIns.DataModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("HOUSE_KEEPING_TASK")]
    public class HouseKeepingTask : BaseEntity
    {
        [Key]
        [Column("HOUSE_KEEPING_TASK_ID")]
        public long HouseKeepingTaskId { get; set; }

        [Required]
        [Column("RESERVATION_ID_NO")]
        [StringLength(13)]
        public string ReservationIdNo { get; set; }

        [Required]
        [Column("ROOM_NO")]
        [StringLength(100)]
        public string RoomNo { get; set; }

        [Required]
        [Column("IS_FINISHED")]
        public bool IsFinished { get; set; }

        [Required]
        [Column("CHECK_IN_DATE")]
        [StringLength(20)]
        public string CheckInDate { get; set; }
    }
}