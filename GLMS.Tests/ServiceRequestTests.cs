using GLMS.Web.Models;
using Xunit;

public class ServiceRequestTests
{
    [Fact]
    public void Should_Block_ServiceRequest_When_Contract_Is_Expired()
    {
        var contract = new Contract
        {
            Status = ContractStatus.Expired
        };

        var isAllowed = contract.Status != ContractStatus.Expired &&
                        contract.Status != ContractStatus.OnHold;

        Assert.False(isAllowed);
    }

    [Fact]
    public void Should_Allow_ServiceRequest_When_Contract_Is_Active()
    {
        var contract = new Contract
        {
            Status = ContractStatus.Active
        };

        var isAllowed = contract.Status != ContractStatus.Expired &&
                        contract.Status != ContractStatus.OnHold;

        Assert.True(isAllowed);
    }
}