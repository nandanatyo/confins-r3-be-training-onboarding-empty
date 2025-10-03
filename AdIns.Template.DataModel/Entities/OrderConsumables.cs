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
    [Table("ORDER_CONSUMABLES")]
    public partial class OrderConsumables : BaseEntity
    {
        [Key]
        [Column("ORDER_CONSUMABLES_ID")]
        public long OrderConsumablesId { get; set; }

        [Column("CUST_NAME")]
        [Required, StringLength(100)]
        public string CustName { get; set; }

        [Column("CONSUMABLES_NAME")]
        [Required, StringLength(100)]
        public string ConsumablesName  { get; set; }
    }
}
