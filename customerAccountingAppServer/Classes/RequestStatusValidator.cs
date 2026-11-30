namespace customerAccountingAppServer.Classes;

public static class RequestStatusValidator
{
    public static string? Validate(
        int currentStatusId,
        int? currentUkDecision,
        int? newStatusId)
    {
        if (newStatusId is null || newStatusId < 1 || newStatusId > 5)
        {
            return "Некорректный статус заявки.";
        }

        if (currentStatusId == 1 && newStatusId != 1 && newStatusId != 2)
        {
            return "Из статуса «Новая» можно перевести только в «Направлено в УК».";
        }

        if (currentStatusId == 3 && currentUkDecision is not (1 or 2))
        {
            return "Для заявки с ответом УК не указана ответственная сторона.";
        }

        if (currentStatusId == 3 && newStatusId != 4)
        {
            return "Из статуса «Получен ответ от УК» можно перевести только в «В работе».";
        }

        if (currentStatusId == 4 && newStatusId != 4)
        {
            return "Статус «В работе» изменяется автоматически после ответа по работам.";
        }

        if (currentStatusId == 5 && newStatusId != 5)
        {
            return "Выполненную заявку нельзя перевести в другой статус.";
        }

        return null;
    }
}
