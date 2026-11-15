using customerAccountingAppServer.Classes.databaseTables;
using customerAccountingAppServer.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace customerAccountingApp.Tests;

public class RequestsControllerTests
{
    [Fact]
    public async Task WhenWorkResponseRequestIdIsInvalid()
    {
        var controller = new RequestsController(null!, null!);

        var result = await controller.ReceiveUkWorkResponse(new UkWorkResponseDto
        {
            RequestId = 0,
            WorkComment = "Работы выполнены"
        });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task WhenWorkResponseCommentIsEmpty()
    {
        var controller = new RequestsController(null!, null!);

        var result = await controller.ReceiveUkWorkResponse(new UkWorkResponseDto
        {
            RequestId = 1,
            WorkComment = ""
        });

        Assert.IsType<BadRequestObjectResult>(result);
    }
}
