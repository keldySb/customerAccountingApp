using customerAccountingAppServer.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace customerAccountingApp.Tests;

public class AuthorizationControllerTests
{
    [Fact]
    public async Task WhenLoginIsEmpty()
    {
        var controller = new AuthorizationController(null!);

        var result = await controller.Login(new LoginRequest
        {
            Login = "",
            Password = "123"
        });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task WhenPasswordIsEmpty()
    {
        var controller = new AuthorizationController(null!);

        var result = await controller.Login(new LoginRequest
        {
            Login = "admin",
            Password = ""
        });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task WhenRequestIsEmpty()
    {
        var controller = new AuthorizationController(null!);

        var result = await controller.Login(new LoginRequest());

        Assert.IsType<BadRequestObjectResult>(result);
    }
}
