using AdIns.DataModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("CATEGORY")] //Table Name
    [Index(nameof(ParentId), Name = "IX_Category_Parent")]
    public partial class Category : BaseEntity
    {
        public Category()
        {
            Products = new HashSet<Product>();
            ChildCategories = new HashSet<Category>();
        }

        [Key]
        [Column("CATEGORY_ID")]
        public long CategoryId { get; set; } //Getter setter

        [Column("CATEGORY_NAME")]
        [Required, StringLength(100)]
        public string CategoryName { get; set; }

        [Column("IS_PARENT")]
        [Required]
        public bool IsParent { get; set; }

        [Column("PARENT_ID")]
        public long? ParentId { get; set; } //(?) digunakan biar durable


        //Untuk menghubungkan dari Product ke Category
        [InverseProperty(nameof(Product.Categories))] //Inverse Property
        public virtual ICollection<Product> Products { get; set; }

        //Untuk menghubungkan dari Category ke Category
        [ForeignKey(nameof(ParentId))]

        [InverseProperty(nameof(ChildCategories))]
        public virtual Category ParentCategories { get; set; }

        [InverseProperty(nameof(ParentCategories))]
        public virtual ICollection<Category> ChildCategories { get; set; }

    }
}
