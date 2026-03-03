using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.DataModel
{
    public abstract class BaseEntity
    {
        [Column("DTM_CRT")]
        public DateTime DtmCrt { get; set; } = DateTime.Now;

        [Column("DTM_UPD")]
        public DateTime DtmUpd { get; set; } = DateTime.Now;

        [Column("USR_CRT")]
        public string UsrCrt { get; set; } = "SYSTEM";

        [Column("USR_UPD")]
        public string UsrUpd { get; set; } = "SYSTEM";

        [Column("INTEGRITY_VALUE")]
        public string IntegrityValue { get; set; } = "";
    }
}