using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace customerAccountingApp.Tests;

public sealed record RequestLogEvent(
    DateTimeOffset Timestamp,
    string ServiceName,
    string Message,
    string? Parameters = null);

public static class RequestLogWriter
{
    private static readonly Regex LocalhostUrl = new(
        @"https?://localhost:\d+",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static void WriteTxt(IEnumerable<RequestLogEvent> events, string path)
    {
        IEnumerable<string> lines = events.Select(ToTxtLine);

        File.WriteAllLines(path, lines, new UTF8Encoding(false));
    }

    public static void WriteCsv(IEnumerable<RequestLogEvent> events, string path)
    {
        List<string> lines = new()
        {
            Quote("Дата"),
            Quote("Название сервиса"),
            Quote("Сообщение"),
            Quote("Параметры")
        };

        string header = string.Join(",", lines);

        IEnumerable<string> eventLines = events.Select(ToCsvLine);

        File.WriteAllLines(
            path,
            new[] { header }.Concat(eventLines),
            new UTF8Encoding(true));
    }

    private static string ToTxtLine(RequestLogEvent logEvent)
    {
        string line = string.Join(
            ", ",
            Quote(logEvent.Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)),
            Quote(logEvent.ServiceName),
            logEvent.Message);

        if (!string.IsNullOrWhiteSpace(logEvent.Parameters))
        {
            line += ", " + logEvent.Parameters;
        }

        return LocalhostUrl.Replace(line, "http://msktsgw:8081");
    }

    private static string ToCsvLine(RequestLogEvent logEvent)
    {
        string line = string.Join(
            ",",
            Quote(logEvent.Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)),
            Quote(logEvent.ServiceName),
            Quote(logEvent.Message),
            Quote(logEvent.Parameters ?? string.Empty));

        return LocalhostUrl.Replace(line, "http://msktsgw:8081");
    }

    private static string Quote(string value)
    {
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    private static DateTimeOffset At(string value)
    {
        return DateTimeOffset.Parse(value, CultureInfo.InvariantCulture);
    }
}

public static class Request49LogExample
{
    private const string ServiceName = "customerAccountingAppServer";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static IReadOnlyList<RequestLogEvent> Create()
    {
        return new List<RequestLogEvent>
        {
            new(
                At("2026-11-19T21:30:39.775+05:00"),
                ServiceName,
                "Получено сообщение",
                Json(new
                {
                    requestId = 49,
                    lastName = "Филиппов",
                    firstName = "Никита",
                    middleName = "Юрьевич",
                    phone = "+7 (977) 546-48-77",
                    address = "г. Пермь, ул. Гагарина, д. 8",
                    apartment = "13",
                    reason = "Обращение по качеству отопления",
                    category = "В моей квартире нет отопления во всех помещениях",
                    regularity = "Последнюю неделю",
                    comment = "",
                    statusId = 1,
                    status = "Новая"
                })),

            new(
                At("2026-11-19T21:31:20.500+05:00"),
                ServiceName,
                "Отправка исходящего запроса {method: 'POST', url: \"http://localhost:5080/api/uk/requests\"}",
                Json(new
                {
                    sourceRequestId = 49,
                    organizationId = 2,
                    organizationName = "УК «Комфорт»",
                    address = "г. Пермь, ул. Гагарина, д. 8",
                    apartment = "13",
                    clientName = "Филиппов Никита Юрьевич",
                    phone = "+7 (977) 546-48-77",
                    reason = "Обращение по качеству отопления",
                    category = "В моей квартире нет отопления во всех помещениях",
                    regularity = "Последнюю неделю",
                    clientDescription = "",
                    createdTime = "2026-11-19T21:30:39.775"
                })),

            new(
                At("2026-11-19T21:31:21.018+05:00"),
                ServiceName,
                "Отправка исходящего запроса {method: 'POST', url: \"http://localhost:7070/api/notifications/client\"}",
                Json(new
                {
                    requestId = 49,
                    clientName = "Филиппов Никита Юрьевич",
                    notificationType = "none",
                    message = "Заявка №49 направлена в УК"
                })),

            new(
                At("2026-11-19T21:31:48.050+05:00"),
                ServiceName,
                "Получен ответ на исходящий запрос {method: 'POST', url: \"http://localhost:5080/api/uk/requests\"}"),

            new(
                At("2026-11-19T21:32:00.500+05:00"),
                ServiceName,
                "Отправка исходящего запроса {method: 'POST', url: \"http://localhost:5080/api/uk/requests/work-data\"}",
                Json(new
                {
                    sourceRequestId = 49,
                    priorityId = 2,
                    priority = "Средний",
                    plannedCompletionTime = "2026-11-21T00:00:00",
                    dispatcherDescription = "Проверить систему отопления по адресу"
                })),

            new(
                At("2026-11-19T21:32:01.000+05:00"),
                ServiceName,
                "Отправка исходящего запроса {method: 'POST', url: \"http://localhost:7070/api/notifications/client\"}",
                Json(new
                {
                    requestId = 49,
                    clientName = "Филиппов Никита Юрьевич",
                    notificationType = "none",
                    status = "В работе",
                    message = "Заявка №49 переведена в статус «В работе»"
                })),

            new(
                At("2026-11-19T21:33:39.000+05:00"),
                ServiceName,
                "Получен ответ на исходящий запрос {method: 'POST', url: \"http://localhost:5080/api/uk/requests/work-data\"}"),

            new(
                At("2026-11-19T21:33:39.020+05:00"),
                ServiceName,
                "Отправка исходящего запроса {method: 'POST', url: \"http://localhost:5080/api/uk/requests/notify\"}",
                Json(new
                {
                    requestId = 49,
                    status = "Выполнено",
                    workComment = "Работы выполнены"
                })),

            new(
                At("2026-11-19T21:33:39.500+05:00"),
                ServiceName,
                "Исходящее сообщение отправлено в message.status с routing key: requests.OK")
        };
    }

    private static string Json(object value)
    {
        return JsonSerializer.Serialize(value, JsonOptions);
    }

    private static DateTimeOffset At(string value)
    {
        return DateTimeOffset.Parse(value, CultureInfo.InvariantCulture);
    }
}
