using customerAccountingAppServer.Classes;
using customerAccountingAppServer.Classes.databaseTables;
using customerAccountingAppServer.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace customerAccountingApp.Tests;

public class AddressesControllerTests
{
    private static AddressesController CreateController()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] =
                    "Host=localhost;Port=5432;Username=postgres;Password=123;Database=uk_applications_db"
            })
            .Build();

        return new AddressesController(new DataBaseConnection(configuration));
    }

    [Fact]
    public async Task WhenCityIsEmpty()
    {
        var controller = CreateController();

        var result = await controller.EnsureAddress(new EnsureAddressDto
        {
            City = "",
            Street = "Ленина",
            HouseNumber = "10",
            OrganizationName = "УК Комфорт"
        });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task WhenOrganizationIsEmpty()
    {
        var controller = CreateController();

        var result = await controller.EnsureAddress(new EnsureAddressDto
        {
            City = "Пермь",
            Street = "Ленина",
            HouseNumber = "10",
            OrganizationName = ""
        });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task WhenAllFieldsAreEmpty()
    {
        var controller = CreateController();

        var result = await controller.EnsureAddress(new EnsureAddressDto());

        Assert.IsType<BadRequestObjectResult>(result);
    }
}
