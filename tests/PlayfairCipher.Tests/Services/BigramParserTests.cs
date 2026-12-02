using PlayfairCipher.Core.Services;

namespace PlayfairCipher.Tests.Services;

public class BigramParserTests
{
    [Theory]
    [InlineData("", "")]
    [InlineData("AHOJ", "AH OJ")]
    [InlineData("BALLOON", "BA LX LO ON")]
    [InlineData("HELLO", "HE LX LO")]
    [InlineData("HELO", "HE LO")]
    [InlineData("KOT", "KO TX")]
    [InlineData("FOX", "FO XQ")]        // paradox zo zadania: text končí na X
    [InlineData("XX", "XQ XQ")]
    [InlineData("QQ", "QX QX")]
    [InlineData("ABBA", "AB BA")]       // rovnaké písmená v rôznych dvojiciach sa nedelia
    public void ParseToBigrams_SplitsTextIntoPairs(string text, string expected)
    {
        Assert.Equal(expected, string.Join(' ', BigramParser.ParseToBigrams(text)));
    }
}
