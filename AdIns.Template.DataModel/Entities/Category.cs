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
    [Table("CATEGORY")]
    public partial class Category : BaseEntity
    {
        public Category()
        {
            Products = new HashSet<Product>();

        }

        [Key]
        [Column("CATEGORY_ID")]
        public long CategoryId { get; set; }

        [Column("CATEGORY_NAME")]
        [Required, StringLength(100)]
        public string CategoryName { get; set; }

        [Column("IS_PARENT")]
        [Required]
        public bool IsParent { get; set; }

        [Column("PARENT_ID")]
        [Required]
        public long? Parent_Id { get; set; }

        //Inverse Property Category -> PRODUCT
        [InverseProperty(nameof(Product.Categories))]
        public virtual ICollection<Product> Products { get; set; }

    }
}
