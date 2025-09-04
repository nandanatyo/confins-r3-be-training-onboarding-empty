namespace AdIns.Prototype.DTO.CustomObj.Journal
{
    public class JrMItemValueGroupObj
    {
        public string Descr { get; set; }
        public string ProductCode { get; set; }
        public string ApCode { get; set; }
        public string ApNo { get; set; }

        public decimal OutAmt { get; set; } = 0;  // nullable supaya bisa kosong
    }
}
