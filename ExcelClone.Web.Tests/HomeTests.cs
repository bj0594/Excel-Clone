using Bunit;
using ExcelClone.Web.Pages;

namespace ExcelClone.Web.Tests;

public class HomeTests : BunitContext
{
    [Fact]
    public void Home_Opens_ShowsTheWelcome()
    {
        // Act
        var page = Render<Home>();

        // Assert
        Assert.Contains("EXCEL CLONE", page.Find(".screen").TextContent);
    }
}
