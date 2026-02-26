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
    // 1. Nama table
    [Table("CUST")]
    public partial class Cust : BaseEntity
    {
        // 2. Relationship
        public Cust()
        {
            Cust_Addrs = new HashSet<Cust_Addr>();
            Wishlists = new HashSet<Wishlist>();
        }

        // 3. Entity
        [Key]
        [Column("CUST_ID")]
        public long Cust_Id { get; set; }

        [Column("CUST_FULL_NAME")]
        [Required]
        [StringLength(100)]
        public string CustFullName { get; set; }

        [Column("DOB")]
        [Required]
        public DateTime Dob { get; set; }

        [Column("REF_IDENTITY_TYPE_ID")]
        [Required]
        public long Ref_Identity_Type_Id { get; set; }

        [Column("BANK_NAME")]
        [Required]
        [StringLength(50)]
        public string Bank_Name { get; set; }

        [Column("BANK_BRANCH")]
        [Required]
        [StringLength(50)]
        public string Bank_Branch { get; set; }

        [Column("BANK_ACCOUNT_ID")]
        [Required]
        [StringLength(10)]
        public string Bank_Account_Id { get; set; }

        [Column("ID_NO")]
        [Required]
        [StringLength(20)]
        public string IdNo { get; set; }

        [Column("GENDER")]
        [Required]
        [StringLength(1)]
        public string Gender { get; set; }

        [Column("IS_MARRIED")]
        [Required]
        public bool IsMarried { get; set; }

        // 4. Inverse Property
        [ForeignKey(nameof(Ref_Identity_Type_Id))]
        [InverseProperty(nameof(Ref_Identity_Type.Custs))]
        public virtual Ref_Identity_Type Identity_Types { get; set; }

        [InverseProperty(nameof(Cust_Addr.Custs))]
        public virtual ICollection<Cust_Addr> Cust_Addrs { get; set; }

        [InverseProperty(nameof(Wishlist.Custs))]
        public virtual ICollection<Wishlist> Wishlists { get; set; }
    }
}
