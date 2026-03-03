using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("GUEST")]
    public partial class Guest : BaseEntity
    {
        //constructor 1 to many ke RESERVATION
        public Guest()
        {
            Reservations = new HashSet<Reservation>();
        }
        //entity
        [Key]
        [Column("GUEST_ID")]
        public long GuestId { get; set; }

        [Column("FULL_NAME")]
        [StringLength(100)]
        [Required]
        public string FullName { get; set; }

        [Column("EMAIL")]
        [StringLength(100)]
        [Required]
        public string Email { get; set; }

        [Column("ID_NO")]
        [Required]
        [StringLength(15)]
        public string IdNo { get; set; }

        [Column("PHONE")]
        [StringLength(15)]
        [Required]
        public string Phone { get; set; }

        [Column("IS_VIP")]
        [Required]
        public bool IsVip { get; set; }

        [Column("ADDRESS")]
        [Required]
        [StringLength(200)]
        public string Address { get; set; }

        [Column("ZIP_CODE")]
        [Required]
        [StringLength(10)]
        public string ZipCode { get; set; }

        [Column("KECAMATAN")]
        [Required]
        [StringLength(50)]
        public string Kecamatan { get; set; }


        [Column("KELURAHAN")]
        [Required]
        [StringLength(50)]
        public string Kelurahan { get; set; }

        [Column("CITY")]
        [Required]
        [StringLength(50)]
        public string City { get; set; }
        //inverse property


        //inverse ke RESERVATION
        [InverseProperty(nameof(Reservation.Guests))]
        public virtual ICollection<Reservation> Reservations { get; set; }
    }
}
