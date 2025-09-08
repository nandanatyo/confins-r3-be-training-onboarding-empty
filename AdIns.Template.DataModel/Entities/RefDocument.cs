using AdIns.DataModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("REF_DOCUMENT")]
    public partial class RefDocument : BaseEntity
    {
        public RefDocument()
        {
            RefDocument_Reseller = new HashSet<Reseller>();
        }
        [Key]
        [Column("REF_DOCUMENT_ID")]
        public long RefDocumentId { get; set; }

        [Column("DOCUMENT_NAME")]
        [Required]
        [StringLength(100)]
        public string DocumentName { get; set; }

        [InverseProperty(nameof(Reseller.Reseller_RefDocument))]
        public virtual ICollection<Reseller> RefDocument_Reseller { get; set; }
    }
}
