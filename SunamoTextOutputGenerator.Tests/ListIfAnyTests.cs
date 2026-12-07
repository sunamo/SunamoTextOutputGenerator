namespace SunamoTextOutputGenerator.Tests;

/// <summary>
/// Tests of ListIfAny.
/// </summary>
public class ListIfAnyTests
{
    /// <summary>
    /// An empty list writes nothing, a filled one writes the header and the items.
    /// </summary>
    [Fact]
    public void ListIfAnySkipsEmptyList()
    {
        var generator = new TextOutputGenerator();
        generator.ListIfAny(new List<string>(), "Header");
        Assert.Equal(string.Empty, generator.ToString());

        generator.ListIfAny(new List<string> { "item" }, "Header");
        Assert.Contains("Header:", generator.ToString());
        Assert.Contains("item", generator.ToString());
    }
}
