namespace AdvancedOtusHome.Tests;

/// <summary>
/// Тесты базовых операций SimpleStore: Set, Get, Delete.
/// xUnit создаёт новый экземпляр класса на каждый тест, поэтому хранилище у каждого теста своё.
/// </summary>
public class SimpleStoreTests : IDisposable
{
    private readonly SimpleStore _store = new();

    /// <summary>Сохранённое значение читается по тому же ключу.</summary>
    [Fact]
    public void Get_AfterSet_ReturnsStoredValue()
    {
        byte[] value = [1, 2, 3];

        _store.Set("key", value);

        Assert.Equal(value, _store.Get("key"));
    }

    /// <summary>Повторный Set по тому же ключу заменяет старое значение.</summary>
    [Fact]
    public void Set_ExistingKey_OverwritesValue()
    {
        _store.Set("key", [1, 2, 3]);

        _store.Set("key", [4, 5]);

        Assert.Equal([4, 5], _store.Get("key"));
    }

    /// <summary>Get по несуществующему ключу возвращает null.</summary>
    [Fact]
    public void Get_MissingKey_ReturnsNull()
    {
        Assert.Null(_store.Get("missing"));
    }

    /// <summary>После Delete значение по ключу больше не читается.</summary>
    [Fact]
    public void Get_AfterDelete_ReturnsNull()
    {
        _store.Set("key", [1]);

        _store.Delete("key");

        Assert.Null(_store.Get("key"));
    }

    /// <summary>Удаление несуществующего ключа не бросает исключение.</summary>
    [Fact]
    public void Delete_MissingKey_DoesNotThrow()
    {
        var exception = Record.Exception(() => _store.Delete("missing"));

        Assert.Null(exception);
    }

    /// <summary>Ключи чувствительны к регистру: "key" и "KEY" — разные ключи.</summary>
    [Fact]
    public void Keys_AreCaseSensitive()
    {
        _store.Set("key", [1]);

        Assert.Null(_store.Get("KEY"));
    }
    
    public void Dispose()
    {
        _store.Dispose();
    }
}
