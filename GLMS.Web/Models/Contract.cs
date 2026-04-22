namespace GLMS.Web.Models
{
    public enum ContractStatus
    {
        Draft,
        Active,
        Expired,
        OnHold
    }

    public class Contract
    {
        public int Id { get; set; }

        public int ClientId { get; set; }
        public Client Client { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public ContractStatus Status { get; set; }
        public string ServiceLevel { get; set; }

        public string FilePath { get; set; } = "";

        public List<ServiceRequest> ServiceRequests { get; set; } = new();
    }
}
