using GLMS.Web.Models;

namespace GLMS.Web.Services
{
    public class ContractFactory
    {
        public static Contract Create(string type)
        {
            if (type == "Premium")
                return new Contract { ServiceLevel = "Premium" };

            return new Contract { ServiceLevel = "Standard" };
        }
    }
}
