namespace AdvancedOtusHome.Tests;

public class SimpleStoreConcurrencyTests : IDisposable
{
    private readonly SimpleStore _store = new();

    [Fact]
    public async Task MultiThread_ShouldBeOk()
    {
        //Arrange
        byte[] value = [1, 2, 3];
        int gets = 1000;
        int sets = 1000;
        _store.Set("key0", value);

        //Act
        var getTasks = Enumerable.Range(0, gets).Select(i => Task.Run(() => _store.Get("key" + i)));
        var setTasks = Enumerable.Range(0, sets).Select(i => Task.Run(() => _store.Set("key" + i, [(byte)i])));
        await Task.WhenAll(getTasks.Concat(setTasks));
        
        //Assert

        var statistics = _store.GetStatistics();
        Assert.Equal(0, statistics.deleteCount);
        Assert.Equal(gets, statistics.getCount);
        Assert.Equal(sets + 1, statistics.setCount);

        for (int i = 0; i < sets; i++)
            Assert.Equal(new[] { (byte)i }, _store.Get("key" + i));
    }

    public void Dispose()
    {
        _store.Dispose();
    }
}
