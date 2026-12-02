using PlayfairCipher.Core.Model;
using PlayfairCipher.Core.Services;

namespace PlayfairCipher.Tests.Services;

public class PlayfairCipherServiceTests
{
    // Tabuľka s kľúčom MONARCHY:  MONAR / CHYBD / EFGIK / LPQST / UVWXZ
    [Theory]
    [InlineData("AR", "RM")] // riadok
    [InlineData("MU", "CM")] // stĺpec
    [InlineData("HS", "BP")] // obdĺžnik
    public void Encrypt_AppliesTableRules(string pair, string expected)
    {
        Assert.Equal(expected, PlayfairCipherService.Encrypt(pair, "MONARCHY", AlphabetMode.English));
        Assert.Equal(pair, PlayfairCipherService.Decrypt(expected, "MONARCHY", AlphabetMode.English));
    }

    // Príklad z Wikipédie, na ktorú odkazuje zadanie.
    [Fact]
    public void WikipediaExample_MatchesInBothDirections()
    {
        const string key = "PLAYFAIR EXAMPLE";
        const string cipherText = "BMODZ BXDNA BEKUD MUIXM MOUVI F";

        Assert.Equal(cipherText, PlayfairCipherService.Encrypt("Hidethegoldinthetreestump", key, AlphabetMode.English));
        Assert.Equal("HIDETHEGOLDINTHETREESTUMP", PlayfairCipherService.Decrypt(cipherText.ToLower(), key, AlphabetMode.English));
    }

    // Šifrové texty boli vypočítané mimo tohto projektu.
    [Theory]
    [InlineData(AlphabetMode.Czech, "OBRFT AJTJM BAKGL NTAJT JMBAK JSJKC ITCKT JMRZQ ITCKT JMRZX TAJTJ MBAVQ KMAXT AJTJM BAVZC KTJMR TARLU V")]
    [InlineData(AlphabetMode.English, "OBAFU AKUKM BALFV HUAKU KMBAL IKBLC IUCLU KMRAX IUCLU KMRZW UAKUK MBAVS KLWSU AKUKM BAVZC LUKMR UAAPL Z")]
    public void Encrypt_MatchesReference(AlphabetMode mode, string expected)
    {
        Assert.Equal(expected, PlayfairCipherService.Encrypt("Ahoj Pepo, sejdeme se v 5 u mostu.", "Monarchy", mode));
    }

    [Theory]
    [InlineData("ABC")]  // nepárna dĺžka
    [InlineData("AJ")]   // J v anglickej tabuľke nie je
    [InlineData("A1")]
    [InlineData("AA")]   // Playfair nikdy nevytvorí dvojicu rovnakých písmen
    public void Decrypt_ThrowsException_WhenCipherTextIsInvalid(string cipherText)
    {
        Assert.Throws<ArgumentException>(() => PlayfairCipherService.Decrypt(cipherText, "KEY", AlphabetMode.English));
    }

    [Theory]
    [InlineData("")]
    [InlineData("1!")]
    public void BothOperations_ThrowException_WhenKeyHasNoLetter(string key)
    {
        Assert.Throws<ArgumentException>(() => PlayfairCipherService.Encrypt("AB", key, AlphabetMode.Czech));
        Assert.Throws<ArgumentException>(() => PlayfairCipherService.Decrypt("AB", key, AlphabetMode.Czech));
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void EmptyInput_GivesEmptyOutput(string? text)
    {
        Assert.Equal("", PlayfairCipherService.Encrypt(text!, "KEY", AlphabetMode.Czech));
        Assert.Equal("", PlayfairCipherService.Decrypt(text!, "KEY", AlphabetMode.Czech));
    }
}
