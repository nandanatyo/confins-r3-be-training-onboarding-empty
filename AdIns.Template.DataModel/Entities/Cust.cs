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
    [Table("CUST")]
    public partial class Cust: BaseEntity
    {
        //Relationship
        //One to many ke CustAddr
        public Cust()
        {
            CustAddrs = new HashSet<CustAddr>();
            Wishlists = new HashSet<Wishlist>(); 
        }

        //Entity
        [Key]
        [Column("CUST_ID")]
        public long CustId { get; set; }

        [Column("CUST_FULL_NAME")]
        [Required]
        [StringLength(100)]
        public string CustFullName { get; set; }

        [Column("DOB")]
        [Required]
        public DateTime Dob { get; set; }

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

        [Column("REF_IDENTITY_TYPE_ID")]
        public int RefIdentityTypeId { get; set; }

        //Inverse property
        [ForeignKey(nameof(RefIdentityTypeId))]
        [InverseProperty(nameof(Identity.Customer))]
        public virtual Identity Identities { get; set; }

        [InverseProperty(nameof(CustAddr.Customer))]
        public virtual ICollection<CustAddr> CustAddrs { get; set; }

        [InverseProperty(nameof(Wishlist.Customer))]
        public virtual ICollection<Wishlist> Wishlists { get; set; } 
    }
}
