using finalExam_diplom_.classes.databaseTables;
using Xunit;

namespace customerAccountingApp.Tests;

public class ClientsRequestTableTests
{
    [Fact]
    public void WhenDecisionIsNull()
    {
        var request = new ClientsRequestTable
        {
            Uk_decision = null
        };

        Assert.Equal(string.Empty, request.Uk_decision_text);
    }

    [Fact]
    public void WhenProblemIsOnUkrSide()
    {
        var request = new ClientsRequestTable
        {
            Uk_decision = 1
        };

        Assert.False(string.IsNullOrWhiteSpace(request.Uk_decision_text));
    }

    [Fact]
    public void WhenProblemIsOnOurSide()
    {
        var request = new ClientsRequestTable
        {
            Uk_decision = 2
        };

        Assert.False(string.IsNullOrWhiteSpace(request.Uk_decision_text));
    }
}
