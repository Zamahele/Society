using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using SocietyApp.Documents;
using SocietyApp.Models;

namespace SocietyApp.Tests.Documents;

public class ApplicationFormPdfDocumentTests
{
    [Theory]
    [InlineData("Give Compassion NPC")]
    [InlineData("A & B <Community> Society")]
    public void GenerateImages_WithOrganizationName_RendersFormOnOnePage(string organizationName)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        var document = new ApplicationFormPdfDocument(new PublicSiteSettings { OrganizationName = organizationName });

        var pages = document.GenerateImages(new ImageGenerationSettings { ImageFormat = ImageFormat.Png, RasterDpi = 144 }).ToArray();

        Assert.Single(pages);
    }
}
