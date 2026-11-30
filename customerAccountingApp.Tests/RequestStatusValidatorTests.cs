using customerAccountingAppServer.Classes;
using Xunit;

namespace customerAccountingApp.Tests;

public class RequestStatusValidatorTests
{
    [Fact]
    public void NewRequest_CanMoveToSentToUk()
    {
        Assert.Null(RequestStatusValidator.Validate(1, null, 2));
    }

    [Fact]
    public void NewRequest_CannotMoveDirectlyToWork()
    {
        Assert.NotNull(RequestStatusValidator.Validate(1, null, 4));
    }

    [Fact]
    public void UkResponse_CanMoveToWork()
    {
        Assert.Null(RequestStatusValidator.Validate(3, 1, 4));
        Assert.Null(RequestStatusValidator.Validate(3, 2, 4));
    }

    [Fact]
    public void UkResponse_CannotMoveBackToUk()
    {
        Assert.NotNull(RequestStatusValidator.Validate(3, 1, 2));
    }

    [Fact]
    public void UkResponse_RequiresResponsibleSide()
    {
        Assert.NotNull(RequestStatusValidator.Validate(3, null, 4));
    }

    [Fact]
    public void Work_CanStayInWork()
    {
        Assert.Null(RequestStatusValidator.Validate(4, 1, 4));
    }

    [Fact]
    public void Work_CannotMoveToCompletedManually()
    {
        Assert.NotNull(RequestStatusValidator.Validate(4, 1, 5));
    }

    [Fact]
    public void Completed_CannotMoveBack()
    {
        Assert.NotNull(RequestStatusValidator.Validate(5, 1, 2));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(6)]
    public void UnknownStatus_IsRejected(int? newStatusId)
    {
        Assert.NotNull(RequestStatusValidator.Validate(1, null, newStatusId));
    }
}
