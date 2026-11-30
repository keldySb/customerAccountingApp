using System.IO;
using System.IO.Compression;
using System.Xml.Linq;
using Xunit;

namespace customerAccountingApp.Tests;

public class ReportTemplateTests
{
    private static string GetTemplatePath()
    {
        return Path.GetFullPath(
            Path.Combine(
                AppContext.BaseDirectory,
                "..",
                "..",
                "..",
                "..",
                "customerAccountingApp",
                "requestsPattern.docx"));
    }

    [Fact]
    public void TemplateDoesNotContainOldStatusOrPlaceholder()
    {
        string path = GetTemplatePath();

        Assert.True(File.Exists(path), $"Не найден шаблон: {path}");

        using ZipArchive archive = ZipFile.OpenRead(path);

        foreach (ZipArchiveEntry entry in archive.Entries)
        {
            if (!entry.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) &&
                !entry.FullName.EndsWith(".rels", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            using StreamReader reader = new StreamReader(entry.Open());
            string content = reader.ReadToEnd();

            Assert.DoesNotContain("Ответ по работам", content);
            Assert.DoesNotContain("COUNTWORKANSWER", content);
        }
    }

    [Fact]
    public void StatusChartContainsFiveCategories()
    {
        string path = GetTemplatePath();

        Assert.True(File.Exists(path), $"Не найден шаблон: {path}");

        using ZipArchive archive = ZipFile.OpenRead(path);
        ZipArchiveEntry chartEntry = archive.GetEntry("word/charts/chart1.xml");

        Assert.NotNull(chartEntry);

        using Stream stream = chartEntry!.Open();
        XDocument chart = XDocument.Load(stream);

        XNamespace c = "http://schemas.openxmlformats.org/drawingml/2006/chart";

        XElement category = chart.Descendants(c + "cat").First();
        XElement values = chart.Descendants(c + "val").First();

        Assert.Equal("5", category.Descendants(c + "ptCount").First().Attribute("val")!.Value);
        Assert.Equal("5", values.Descendants(c + "ptCount").First().Attribute("val")!.Value);

        Assert.Contains("$A$2:$A$6", category.Descendants(c + "f").First().Value);
        Assert.Contains("$B$2:$B$6", values.Descendants(c + "f").First().Value);
    }
}
