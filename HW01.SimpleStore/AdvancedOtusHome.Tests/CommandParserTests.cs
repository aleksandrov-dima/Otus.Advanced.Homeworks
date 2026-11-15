namespace AdvancedOtusHome.Tests;

/// <summary>
/// Тесты CommandParser по сценариям из пункта 5 задания.
/// Span-поля сравниваются через ToString() — так в сообщении об ошибке видна строка.
/// </summary>
public class CommandParserTests
{
    /// <summary>SET с тремя аргументами разбирается на команду, ключ и значение.</summary>
    [Fact]
    public void Parse_SetWithThreeArguments_ReturnsCommandKeyAndValue()
    {
        var result = CommandParser.Parse("SET user:1 data");

        Assert.Equal("SET", result.Command.ToString());
        Assert.Equal("user:1", result.Key.ToString());
        Assert.Equal("data", result.Value.ToString());
    }

    /// <summary>GET с двумя аргументами: команда и ключ заполнены, Value пустой.</summary>
    [Fact]
    public void Parse_GetWithTwoArguments_ReturnsCommandAndKeyWithEmptyValue()
    {
        var result = CommandParser.Parse("GET user:1");

        Assert.Equal("GET", result.Command.ToString());
        Assert.Equal("user:1", result.Key.ToString());
        Assert.True(result.Value.IsEmpty);
    }

    /// <summary>Команда без ключа (или пустой вход) считается некорректной — возвращается default.</summary>
    [Theory]
    [InlineData("GET")]
    [InlineData("GET   ")]
    [InlineData("   ")]
    [InlineData("")]
    public void Parse_CommandWithoutKey_ReturnsDefault(string input)
    {
        var result = CommandParser.Parse(input);

        Assert.True(result.Command.IsEmpty);
        Assert.True(result.Key.IsEmpty);
        Assert.True(result.Value.IsEmpty);
    }

    /// <summary>Лишние пробелы между аргументами, в начале и в конце строки игнорируются.</summary>
    [Theory]
    [InlineData("SET  user:1  data")]
    [InlineData("SET     user:1     data")]
    [InlineData("   SET user:1 data")]
    [InlineData("SET user:1 data   ")]
    [InlineData("  SET   user:1   data  ")]
    public void Parse_SetWithExtraSpaces_IgnoresExtraSpaces(string input)
    {
        var result = CommandParser.Parse(input);

        Assert.Equal("SET", result.Command.ToString());
        Assert.Equal("user:1", result.Key.ToString());
        Assert.Equal("data", result.Value.ToString());
    }

    /// <summary>Пробелы после ключа в GET не превращаются в непустое значение.</summary>
    [Theory]
    [InlineData("GET   user:1")]
    [InlineData("GET user:1   ")]
    [InlineData("  GET   user:1  ")]
    public void Parse_GetWithExtraSpaces_ReturnsEmptyValue(string input)
    {
        var result = CommandParser.Parse(input);

        Assert.Equal("GET", result.Command.ToString());
        Assert.Equal("user:1", result.Key.ToString());
        Assert.True(result.Value.IsEmpty);
    }
}
