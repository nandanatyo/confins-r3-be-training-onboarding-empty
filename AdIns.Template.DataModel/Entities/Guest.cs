using AdIns.DataModel;
using AdIns.Template.DataModel.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("GUEST")]
public class Guest : BaseEntity
{
    public Guest()
    {
        Reservations = new HashSet<Reservation>();
    }

    [Key]
    [Column("GUEST_ID")]
    public long GuestId { get; set; }

    [Required]
    [Column("FULL_NAME")]
    [StringLength(100)]
    public string FullName { get; set; }

    [Required]
    [Column("EMAIL")]
    [StringLength(100)]
    public string Email { get; set; }

    [Required]
    [Column("ID_NO")]
    [StringLength(15)]
    public string IdNo { get; set; }

    [Required]
    [Column("PHONE")]
    [StringLength(15)]
    public string Phone { get; set; }

    [Column("IS_VIP")]
    public bool IsVip { get; set; }

    [Required]
    [Column("ADDRESS")]
    [StringLength(200)]
    public string Address { get; set; }

    [Required]
    [Column("ZIPCODE")]
    [StringLength(10)]
    public string Zipcode { get; set; }

    [Required]
    [Column("KECAMATAN")]
    [StringLength(50)]
    public string Kecamatan { get; set; }

    [Required]
    [Column("KELURAHAN")]
    [StringLength(50)]
    public string Kelurahan { get; set; }

    [Required]
    [Column("CITY")]
    [StringLength(50)]
    public string City { get; set; }

    public virtual ICollection<Reservation> Reservations { get; set; }
}