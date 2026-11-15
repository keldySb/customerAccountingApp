using finalExam_diplom_.controls;
using Xunit;

namespace customerAccountingApp.Tests;

public class PieDataTests
{
    [Fact]
    public void Constructor_StoresNameAndValue()
    {
        var data = new reportControl.PieData("Новые", 5);

        Assert.Equal("Новые", data.Name);
        Assert.Single(data.Values);
        Assert.Equal(5d, data.Values[0]);
    }
}
