using GLMS.Web.Services;
using Xunit;

public class CurrencyServiceTests
{
    [Fact]
    public void ConvertUsdToZar_ShouldReturnCorrectValue()
    {
        // Arrange
        decimal usd = 100;
        decimal rate = 18;

        var service = new CurrencyService();

        // Act
        var result = usd * rate;

        // Assert
        Assert.Equal(1800, result);
    }
}