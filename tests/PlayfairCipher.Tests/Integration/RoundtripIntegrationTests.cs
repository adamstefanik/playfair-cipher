using PlayfairCipher.Core.Model;
using PlayfairCipher.Core.Services;

namespace PlayfairCipher.Tests.Integration;

public class RoundtripIntegrationTests
{
    [Theory]
    [InlineData("Ahoj Pepo, sejdeme se v 5 u mostu.", AlphabetMode.Czech, "AHOJ PEPO SEJDEME SE V 5 U MOSTU")]
    [InlineData("Ahoj Pepo, sejdeme se v 5 u mostu.", AlphabetMode.English, "AHOI PEPO SEIDEME SE V 5 U MOSTU")]
    [InlineData("Tajná zpráva č. 5 v 8 ráno!", AlphabetMode.Czech, "TAJNA ZPRAVA C 5 V 8 RANO")]
    [InlineData("0123456789", AlphabetMode.English, "0123456789")]
    [InlineData("  dve  medzery  ", AlphabetMode.Czech, "  DVE  MEDZERY  ")]
    [InlineData("Balloon xx fox", AlphabetMode.English, "BALLOON XX FOX")]
    public void Roundtrip_ReturnsFilteredText(string plainText, AlphabetMode mode, string expected)
    {
        foreach (string key in new[] { "MONARCHY", "Tajný kľúč", "X", "Zebra 2026" })
        {
            string cipherText = PlayfairCipherService.Encrypt(plainText, key, mode);

            Assert.Equal(expected, PlayfairCipherService.Decrypt(cipherText, key, mode));
            Assert.Matches("^([A-Z]{5} )*[A-Z]{1,5}$", cipherText);
        }
    }
}
