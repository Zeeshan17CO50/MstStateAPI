namespace MstStateAPI.Models
{
    public class MstState
    {
        public long ID { get; set; }
        public string StateCode { get; set; }
        public string State { get; set; }
        public string CountryCode { get; set; }
        public string CersaiStateCode { get; set; }
        public byte ActiveFlag { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
}
