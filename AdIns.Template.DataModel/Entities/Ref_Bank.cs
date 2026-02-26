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
    [Table("REF_BANK")]
    public partial class Ref_Bank : BaseEntity
    {
        // 2. Relationship
        // 3. Entity
        [Key]
        [Column("REF_BANK_ID")]
        public long Ref_Bank_Id { get; set; }

        [Column("BANK_NAME")]
        [Required]
        [StringLength(100)]
        public string Bank_Name { get; set; }

        [Column("BANK_BRANCH")]
        [Required]
        [StringLength(50)]
        public string Bank_Branch { get; set; }
        // 4. Inverse Property
    }
}
