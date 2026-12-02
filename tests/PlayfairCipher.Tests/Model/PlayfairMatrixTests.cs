using PlayfairCipher.Core.Model;

namespace PlayfairCipher.Tests.Model;

public class PlayfairMatrixTests
{
    [Theory]
    [InlineData("MONARCHY", AlphabetMode.English, "MONARCHYBDEFGIKLPQSTUVWXZ")]
    [InlineData("PLAYFAIR EXAMPLE", AlphabetMode.English, "PLAYFIREXMBCDGHKNOQSTUVWZ")] // Wikipedia
    [InlineData("Žluťoučký kůň 2026 w!", AlphabetMode.Czech, "ZLUTOCKYNVABDEFGHIJMPQRSX")]
    [InlineData("JJ", AlphabetMode.English, "IABCDEFGHKLMNOPQRSTUVWXYZ")]
    [InlineData("The quick brown fox jumps over the lazy dog", AlphabetMode.English, "THEQUICKBROWNFXMPSVLAZYDG")]
    public void Letters_StartWithUniqueKeyLetters(string key, AlphabetMode mode, string expected)
    {
        Assert.Equal(expected, new PlayfairMatrix(key, mode).Letters);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("123 !?")]
    public void Constructor_ThrowsException_WhenKeyHasNoLetter(string? key)
    {
        Assert.Throws<ArgumentException>(() => new PlayfairMatrix(key!, AlphabetMode.Czech));
    }
}
