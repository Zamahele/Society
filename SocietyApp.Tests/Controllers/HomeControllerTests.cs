using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using QuestPDF.Infrastructure;
using SocietyApp.Controllers;
using SocietyApp.Tests.TestSupport;

namespace SocietyApp.Tests.Controllers;

public class HomeControllerTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DownloadApplicationForm_ReturnsDownloadOrPreview(bool preview)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        using var db = TestDbFactory.CreateContext();
        var controller = new HomeController(NullLogger<HomeController>.Instance, db)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };

        var result = Assert.IsType<FileContentResult>(await controller.DownloadApplicationForm(preview));

        Assert.Equal("application/pdf", result.ContentType);
        Assert.StartsWith("%PDF-", System.Text.Encoding.ASCII.GetString(result.FileContents, 0, 5));
        if (preview)
        {
            Assert.Equal("inline; filename=\"application-form.pdf\"", controller.Response.Headers.ContentDisposition.ToString());
            Assert.True(string.IsNullOrEmpty(result.FileDownloadName));
        }
        else
        {
            Assert.Equal("application-form.pdf", result.FileDownloadName);
            Assert.False(controller.Response.Headers.ContainsKey("Content-Disposition"));
        }
    }
}
