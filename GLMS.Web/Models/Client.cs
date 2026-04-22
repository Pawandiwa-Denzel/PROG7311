namespace GLMS.Web.Models
{
    public class Client
    {
        public int Id { get; set; } // AUTO GENERATED 
        public string Name { get; set; }
        public string ContactDetails { get; set; }
        public string Region { get; set; }

        public List<Contract> Contracts { get; set; }
    }
}