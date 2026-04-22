using GLMS.Web.Models;

namespace GLMS.Web.Services
{
    public class ContractService
    {
        public bool CanCreateRequest(Contract contract)
        {
            return contract.Status == ContractStatus.Active;
        }
    }
}
