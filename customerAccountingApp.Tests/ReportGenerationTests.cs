using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Xml.Linq;
using finalExam_diplom_.classes;
using Npgsql;
using Xunit;

namespace customerAccountingApp.Tests;

public class ReportGenerationTests
{
    private const string ConnectionString =
        "Host=localhost;Port=5432;Username=postgres;Password=123;Database=uk_applications_db";

    [Fact]
    public async Task ReportIsGenerated_AndStatusChartMatchesDatabase()
    {
        string templatePath = GetTemplatePath();
        string outputPath = Path.Combine(
            Path.GetTempPath(),
            $"report-test-{Guid.NewGuid():N}.docx");

        try
        {
            Dictionary<int, int> databaseCounts = await GetStatusCountsAsync();

            int newCount = databaseCounts.GetValueOrDefault(1);
            int sentUkCount = databaseCounts.GetValueOrDefault(2);
            int answerCount = databaseCounts.GetValueOrDefault(3);
            int workCount = databaseCounts.GetValueOrDefault(4);
            int finishCount = databaseCounts.GetValueOrDefault(5);

            StatisticsClass statistic = new StatisticsClass
            {
                Total = newCount + sentUkCount + answerCount + workCount + finishCount,
                New = newCount,
                SentUK = sentUkCount,
                GetAnswerFromUK = answerCount,
                InWork = workCount,
                Finished = finishCount
            };

            Dictionary<string, string> items = new Dictionary<string, string>
            {
                { "<COUNTNEW>", newCount.ToString() },
                { "<COUNTUK>", sentUkCount.ToString() },
                { "<COUNTANSWER>", answerCount.ToString() },
                { "<COUNTWORK>", workCount.ToString() },
                { "<COUNTFINISH>", finishCount.ToString() },
                { "<FINISHPERCENT>", "0" },
                { "<WORKPERCENT>", "0" },
                { "<NEWPERCENT>", "0" },
                { "<UKPERCENT>", "0" },
                { "<COUNTLOW>", "0" },
                { "<COUNTMIDDLE>", "0" },
                { "<COUNTHIGH>", "0" },
                { "<TIME>", "тестовый период" },
                { "<MIDDLEPERCENT>", "0" },
                { "<HIGHPERCENT>", "0" },
                { "<CURRENTDATE>", DateTime.Now.ToString() }
            };

            Assembly wpfAssembly = typeof(finalExam_diplom_.MainWindow).Assembly;
            Type? wordFileType = wpfAssembly.GetType("finalExam_diplom_.MakeWordFile");

            Assert.NotNull(wordFileType);

            object wordFile = Activator.CreateInstance(wordFileType!, templatePath)!;
            MethodInfo? processMethod = wordFileType!.GetMethod("Process");

            Assert.NotNull(processMethod);

            bool result = (bool)processMethod!.Invoke(
                wordFile,
                new object[] { statistic, items, outputPath })!;

            Assert.True(result);
            Assert.True(File.Exists(outputPath));

            int[] chartValues = ReadStatusChartValues(outputPath);

            Assert.Equal(
                new[] { newCount, sentUkCount, answerCount, workCount, finishCount },
                chartValues);
        }
        finally
        {
            if (File.Exists(outputPath))
                File.Delete(outputPath);
        }
    }

    private static async Task<Dictionary<int, int>> GetStatusCountsAsync()
    {
        Dictionary<int, int> result = new Dictionary<int, int>();

        await using NpgsqlConnection connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();

        await using NpgsqlCommand command = new NpgsqlCommand(
            "SELECT status_id, COUNT(*) FROM clients_requests GROUP BY status_id",
            connection);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            if (!reader.IsDBNull(0))
                result[reader.GetInt32(0)] = (int)reader.GetInt64(1);
        }

        return result;
    }

    private static int[] ReadStatusChartValues(string documentPath)
    {
        using ZipArchive archive = ZipFile.OpenRead(documentPath);

        foreach (ZipArchiveEntry entry in archive.Entries)
        {
            if (!entry.FullName.StartsWith("word/charts/chart", StringComparison.OrdinalIgnoreCase) ||
                !entry.FullName.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            using Stream stream = entry.Open();
            XDocument chart = XDocument.Load(stream);
            XNamespace c = "http://schemas.openxmlformats.org/drawingml/2006/chart";

            XElement? numCache = chart.Descendants(c + "numCache")
                .FirstOrDefault(cache => cache.Descendants(c + "pt").Count() == 5);

            if (numCache == null)
                continue;

            return numCache.Descendants(c + "pt")
                .Select(point => int.Parse(point.Value))
                .ToArray();
        }

        throw new InvalidOperationException("В отчёте не найдена диаграмма с пятью статусами.");
    }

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
}
