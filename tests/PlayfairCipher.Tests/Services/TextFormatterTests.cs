using PlayfairCipher.Core.Services;

namespace PlayfairCipher.Tests.Services;

public class TextFormatterTests
{
    [Theory]
    [InlineData("ASFFSJSDFH", "ASFFS JSDFH")] // príklad zo zadania
    [InlineData("ASFFSJSD", "ASFFS JSD")]
    [InlineData("ASF FSJ\nSD", "ASFFS JSD")]
    [InlineData("A", "A")]
    [InlineData("", "")]
    [InlineData(null, "")]
    public void FormatIntoBlocks_SplitsTextIntoFives(string? text, string expected)
    {
        Assert.Equal(expected, TextFormatter.FormatIntoBlocks(text!));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void FormatIntoBlocks_ThrowsException_WhenBlockSizeIsNotPositive(int blockSize)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TextFormatter.FormatIntoBlocks("ABC", blockSize));
    }

    [Theory]
    [InlineData(" A B\tC\r\nD ", "ABCD")]
    [InlineData("", "")]
    [InlineData(null, "")]
    public void RemoveWhitespace_RemovesSpacesTabsAndNewlines(string? text, string expected)
    {
        Assert.Equal(expected, TextFormatter.RemoveWhitespace(text!));
    }
}
