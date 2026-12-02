using PlayfairCipher.Core.Model;
using PlayfairCipher.Core.Services;

namespace PlayfairCipher.Tests.Services;

public class TextFilterTests
{
    [Theory]
    [InlineData("Příliš!", AlphabetMode.Czech, "PRILIS")]
    [InlineData("Tajná č. 5", AlphabetMode.Czech, "TAJNAXMEZERAXCXMEZERAXXPETX")]
    [InlineData("Jawa", AlphabetMode.Czech, "JAVA")]
    [InlineData("Jawa", AlphabetMode.English, "IAWA")]
    [InlineData("ľúbozvučná", AlphabetMode.English, "LUBOZVUCNA")]
    [InlineData("!>.-,\r\n", AlphabetMode.Czech, "")]
    [InlineData("", AlphabetMode.Czech, "")]
    [InlineData(null, AlphabetMode.Czech, "")]
    public void FilterForEncryption_KeepsOnlyTableLetters(string? text, AlphabetMode mode, string expected)
    {
        Assert.Equal(expected, TextFilter.FilterForEncryption(text!, mode));
    }

    [Theory]
    [InlineData("Tajný kľúč 1!", AlphabetMode.Czech, "TAJNYKLUC")]
    [InlineData("jaw", AlphabetMode.English, "IAW")]
    [InlineData(null, AlphabetMode.Czech, "")]
    public void FilterKey_KeepsOnlyLetters(string? key, AlphabetMode mode, string expected)
    {
        Assert.Equal(expected, TextFilter.FilterKey(key!, mode));
    }

    // Značky číslic nesmú obsahovať J ani W, inak by ich redukcia abecedy pokazila.
    [Theory]
    [InlineData(AlphabetMode.Czech)]
    [InlineData(AlphabetMode.English)]
    public void FilteredText_UsesOnlyTableLetters(AlphabetMode mode)
    {
        string letters = new PlayfairMatrix("A", mode).Letters;
        string filtered = TextFilter.FilterForEncryption("abcdefghijklmnopqrstuvwxyz 0123456789", mode);

        Assert.All(filtered, c => Assert.Contains(c, letters));
    }

    [Theory]
    [InlineData("BALXLOON", "BALLOON")]
    [InlineData("FOXQ", "FOX")]
    [InlineData("XQXQ", "XX")]
    [InlineData("KOTX", "KOT")]
    [InlineData("AHOJ", "AHOJ")]
    [InlineData("XPETXQXMEZERAX", "5 ")]        // Q vložené medzi dve značky
    [InlineData("XMEZERAXAB", " AB")]           // X patrí značke, nie je to výplň medzi A a A
    [InlineData("", "")]
    [InlineData(null, "")]
    public void RestoreDecryptedText_RemovesFillersAndMarkers(string? text, string expected)
    {
        Assert.Equal(expected, TextFilter.RestoreDecryptedText(text!));
    }

    // Známe obmedzenie: skutočné X na mieste, kde by stála výplň, sa od nej nedá odlíšiť.
    [Theory]
    [InlineData("ONYX", "ONY")]
    [InlineData("MAXA", "MAXA")]
    [InlineData("AXAB", "AAB")]
    public void RestoreDecryptedText_CannotDistinguishRealXFromFiller(string text, string expected)
    {
        Assert.Equal(expected, TextFilter.RestoreDecryptedText(text));
    }
}
