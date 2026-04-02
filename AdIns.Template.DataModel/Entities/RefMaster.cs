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
    [Table("REF_MASTER")]
    public partial class RefMaster : BaseEntity
    {
        //Relationship
        //one to many product

        //Entity
        [Key]
        [Column("REF_MASTER_ID")]
        public long RefMasterId { get; set; }

        [Column("MASTER_TYPE")]
        [Required]
        [StringLength(50)]
        public string MasterType { get; set; }

        [Column("MASTER_CODE")]
        [Required]
        [StringLength(20)]
        public string MasterCode { get; set; }

        [Column("DESC")]
        [Required]
        [StringLength(100)]
        public string Desc { get; set; }

        //Inverse Property
    }
}
