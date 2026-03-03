using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    [Table("GUEST")]
    public partial class Guest : BaseEntity
    {
        // Relationship
        public Guest()
        {
            Guest_Reservation = new HashSet<Reservation>();
        }
        // Entity
        [Key]
        [Column("GUEST_ID")]
        public long GuestId { get; set; }

        [Column("FULL_NAME")]
        [Required]
        [StringLength(100)]
        public  string FullName { get; set; }

        [Column("EMAIL")]
        [Required]
        [StringLength(100)]
        public string Email { get; set; }

        [Column("ID_NO")]
        [Required]
        [StringLength(15)]
        public string IdNo { get; set; }

        [Column("PHONE")]
        [Required]
        [StringLength(15)]
        public string Phone {  get; set; }

        [Column("IS_VIP")]
        [Required]
        public bool IsVip { get; set; }

        [Column("ADDRESS")]
        [Required]
        [StringLength(200)]
        public string Address { get; set; }

        [Column("ZIPCODE")]
        [Required]
        [StringLength(10)]
        public string Zipcode { get; set; }

        [Column("KECAMATAN")]
        [Required]
        [StringLength(50)]
        public string Kecamatan {  get; set; }

        [Column("KELURAHAN")]
        [Required]
        [StringLength(50)]
        public string Kelurahan { get; set; }

        [Column("CITY")]
        [Required]
        [StringLength(50)]
        public string City { get; set; }
        // Inverse Property
        [InverseProperty(nameof(Reservation.Reservation_Guest))]
        public virtual ICollection<Reservation> Guest_Reservation { get; set; }
    }
}
