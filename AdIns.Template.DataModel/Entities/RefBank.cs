using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
	[Table("REF_BANK")]
	public partial class RefBank: BaseEntity
	{
		[Key]
		[Column("REF_BANK_ID")]
		public long RefBankId { get; set; }

		[Column("BANK_NAME")]
		[Required, StringLength(100)]
		public string BankName { get; set; }

		[Column("BANK_BRANCH")]
		[Required, StringLength(50)]
		public string BankBranch { get; set; }
	}
}

