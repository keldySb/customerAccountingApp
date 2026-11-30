using customerAccountingAppServer.Classes.databaseTables;
using customerAccountingAppServer.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace customerAccountingApp.Tests;

public class CreateClientRequestValidationTests
{
    private static RequestsController CreateController()
    {
        return new RequestsController(null!, null!);
    }

    [Fact]
    public async Task EmptyRequest_IsRejected()
    {
        var result = await CreateController().CreateClientRequestAsync(null!);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task EmptyPhone_IsRejected()
    {
        var result = await CreateController().CreateClientRequestAsync(new CreateClientRequestDto
        {
            Phone = "",
            AddressId = 1,
            Category = "Отопление"
        });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task EmptyAddress_IsRejected()
    {
        var result = await CreateController().CreateClientRequestAsync(new CreateClientRequestDto
        {
            Phone = "+7 999 000-00-00",
            AddressId = null,
            Category = "Отопление"
        });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task EmptyCategory_IsRejected()
    {
        var result = await CreateController().CreateClientRequestAsync(new CreateClientRequestDto
        {
            Phone = "+7 999 000-00-00",
            AddressId = 1,
            Category = "",
            NotificationType = "none"
        });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task EmailNotificationWithoutEmail_IsRejected()
    {
        var result = await CreateController().CreateClientRequestAsync(new CreateClientRequestDto
        {
            Phone = "+7 999 000-00-00",
            AddressId = 1,
            Category = "Отопление",
            NotificationType = "email",
            Email = null
        });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task TooLongApartmentNumber_IsRejected()
    {
        var result = await CreateController().CreateClientRequestAsync(new CreateClientRequestDto
        {
            Phone = "+7 999 000-00-00",
            AddressId = 1,
            Category = "Отопление",
            Apartment = "12345678901",
            NotificationType = "none"
        });

        Assert.IsType<BadRequestObjectResult>(result);
    }
}
