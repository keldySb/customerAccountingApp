using System;
using System.IO;

namespace customerAccountingApp.Tests;

public class RequestLogExportTests
{
    [Fact]
    public void Writes_request_49_log_as_txt_and_csv()
    {
        var events = Request49LogExample.Create();

        string directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            "request_49_test_logs");

        Directory.CreateDirectory(directory);

        string txtPath = Path.Combine(directory, "request_49_log.txt");
        string csvPath = Path.Combine(directory, "request_49_log.csv");

        RequestLogWriter.WriteTxt(events, txtPath);
        RequestLogWriter.WriteCsv(events, csvPath);

        Assert.True(File.Exists(txtPath));
        Assert.True(File.Exists(csvPath));

        string txt = File.ReadAllText(txtPath);
        string csv = File.ReadAllText(csvPath);

        Assert.Equal(9, File.ReadAllLines(txtPath).Length);
        Assert.Equal(10, File.ReadAllLines(csvPath).Length);

        Assert.DoesNotContain("(от сайта ТСС)", txt);
        Assert.DoesNotContain("(отправка в сайт УК)", txt);
        Assert.Contains("Отправка исходящего запроса", txt);
        Assert.Contains("Получен ответ на исходящий запрос", txt);
        Assert.Contains("message.status", txt);
        Assert.Contains("http://msktsgw:8081/api/uk/requests", txt);
        Assert.DoesNotContain("localhost", txt);
        Assert.Contains("http://msktsgw:8081/api/uk/requests", csv);
        Assert.DoesNotContain("localhost", csv);
        Assert.Contains("\"Дата\",\"Название сервиса\",\"Сообщение\",\"Параметры\"", csv);
    }
}
