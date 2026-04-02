using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    //Table Name
    [Table("REF_CURR")]
    public partial class RefCurr : BaseEntity
    {
        //Relationship
        public RefCurr() 
        {
            OfficeBankAccs = new HashSet<OfficeBankAcc>();
            OthTrxHs = new HashSet<OthTrxH>();
        }

        //Entity
        [Key]
        [Column("REF_CURR_ID")]
        public long RefCurrId { get; set; }

        [Column("CURR_NAME")]
        [Required]
        [StringLength(100)]
        public string CurrName { get; set; }

        [Column("CURR_CODE")]
        [Required]
        [StringLength(5)]
        public string CurrCode { get; set; }

        [Column("IS_ACTIVE")]
        [Required]
        public char IsActive { get; set; }

        //Inverse Property
        [InverseProperty(nameof(OfficeBankAcc.RefCurrs))]
        public virtual ICollection<OfficeBankAcc> OfficeBankAccs { get; set; }

        [InverseProperty(nameof(OthTrxH.RefCurrs))]
        public virtual ICollection<OthTrxH> OthTrxHs { get; set; }
    }
}
