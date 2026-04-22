using GLMS.Web.Services;
using Xunit;

public class FileServiceTests
{
    [Fact]
    public void Should_Allow_Pdf_File()
    {
        var service = new FileService();

        var result = service.IsValidPdf("contract.pdf");

        Assert.True(result);
    }

    [Fact]
    public void Should_Block_Exe_File()
    {
        var service = new FileService();

        var result = service.IsValidPdf("virus.exe");

        Assert.False(result);
    }
}