using System.Text;

namespace AdvancedOtusHome.Tests;

/// <summary>
/// Тесты CommandParser по сценариям из пункта 5 задания.
/// Байтовые поля декодируются из UTF-8 — так в сообщении об ошибке видна строка.
/// </summary>
public class CommandParserTests
{
    /// <summary>SET с тремя аргументами разбирается на команду, ключ и значение.</summary>
    [Fact]
    public void Parse_SetWithThreeArguments_ReturnsCommandKeyAndValue()
    {
        var result = CommandParser.Parse("SET user:1 data"u8);

        Assert.Equal("SET", Encoding.UTF8.GetString(result.Command));
        Assert.Equal("user:1", Encoding.UTF8.GetString(result.Key));
        Assert.Equal("data", Encoding.UTF8.GetString(result.Value));
    }

    /// <summary>GET с двумя аргументами: команда и ключ заполнены, Value пустой.</summary>
    [Fact]
    public void Parse_GetWithTwoArguments_ReturnsCommandAndKeyWithEmptyValue()
    {
        var result = CommandParser.Parse("GET user:1"u8);

        Assert.Equal("GET", Encoding.UTF8.GetString(result.Command));
        Assert.Equal("user:1", Encoding.UTF8.GetString(result.Key));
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
        var result = CommandParser.Parse(Encoding.UTF8.GetBytes(input));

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
        var result = CommandParser.Parse(Encoding.UTF8.GetBytes(input));

        Assert.Equal("SET", Encoding.UTF8.GetString(result.Command));
        Assert.Equal("user:1", Encoding.UTF8.GetString(result.Key));
        Assert.Equal("data", Encoding.UTF8.GetString(result.Value));
    }

    /// <summary>Пробелы после ключа в GET не превращаются в непустое значение.</summary>
    [Theory]
    [InlineData("GET   user:1")]
    [InlineData("GET user:1   ")]
    [InlineData("  GET   user:1  ")]
    public void Parse_GetWithExtraSpaces_ReturnsEmptyValue(string input)
    {
        var result = CommandParser.Parse(Encoding.UTF8.GetBytes(input));

        Assert.Equal("GET", Encoding.UTF8.GetString(result.Command));
        Assert.Equal("user:1", Encoding.UTF8.GetString(result.Key));
        Assert.True(result.Value.IsEmpty);
    }
}
