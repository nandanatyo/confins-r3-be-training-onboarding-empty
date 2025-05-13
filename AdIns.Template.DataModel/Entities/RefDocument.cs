using AdIns.DataModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("REF_DOCUMENT")]
    public partial class RefDocument : BaseEntity
    {
        [Key]
        [Column("REF_DOCUMENT_ID")]
        public long RefDocumentId { get; set; }

        [Column("DOCUMENT_NAME")]
        [Required]
        [StringLength(100)]
        public string DocumentName { get; set; }
    }
}
