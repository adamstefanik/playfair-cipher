using System.Text;
using PlayfairCipher.Core.Model;

namespace PlayfairCipher.Core.Services;

/// <summary>Šifra Playfair. Šifrovanie a dešifrovanie sú nezávislé funkcie.</summary>
public static class PlayfairCipherService
{
    private const int Size = PlayfairMatrix.Size;

    /// <summary>Vyfiltruje a zašifruje text. Výsledok je rozdelený po päticiach znakov.</summary>
    public static string Encrypt(string plainText, string key, AlphabetMode mode)
    {
        var matrix = new PlayfairMatrix(key, mode);
        string filteredText = TextFilter.FilterForEncryption(plainText, mode);
        var result = new StringBuilder();

        foreach (string bigram in BigramParser.ParseToBigrams(filteredText))
        {
            var (row1, column1) = matrix.FindPosition(bigram[0]);
            var (row2, column2) = matrix.FindPosition(bigram[1]);

            if (row1 == row2)
            {
                // Rovnaký riadok: posun o jedno doprava.
                column1 = (column1 + 1) % Size;
                column2 = (column2 + 1) % Size;
            }
            else if (column1 == column2)
            {
                // Rovnaký stĺpec: posun o jedno dole.
                row1 = (row1 + 1) % Size;
                row2 = (row2 + 1) % Size;
            }
            else
            {
                // Obdĺžnik: každé písmeno ostane v riadku a vezme stĺpec druhého.
                (column1, column2) = (column2, column1);
            }

            result.Append(matrix.GetLetter(row1, column1));
            result.Append(matrix.GetLetter(row2, column2));
        }

        return TextFormatter.FormatIntoBlocks(result.ToString());
    }

    /// <summary>Dešifruje text a obnoví v ňom medzery a číslice.</summary>
    public static string Decrypt(string cipherText, string key, AlphabetMode mode)
    {
        var matrix = new PlayfairMatrix(key, mode);
        string compactText = TextFormatter.RemoveWhitespace(cipherText).ToUpperInvariant();
        if (compactText.Length % 2 != 0)
        {
            throw new ArgumentException("Ciphertext must have an even number of letters.");
        }

        var result = new StringBuilder();

        for (int i = 0; i < compactText.Length; i += 2)
        {
            var (row1, column1) = matrix.FindPosition(compactText[i]);
            var (row2, column2) = matrix.FindPosition(compactText[i + 1]);

            if (compactText[i] == compactText[i + 1])
            {
                throw new ArgumentException($"Pair '{compactText.Substring(i, 2)}' cannot occur in a Playfair ciphertext.");
            }

            // Posun o jedno dozadu je v kruhu piatich pozícií to isté ako posun o štyri dopredu.
            if (row1 == row2)
            {
                column1 = (column1 + Size - 1) % Size;
                column2 = (column2 + Size - 1) % Size;
            }
            else if (column1 == column2)
            {
                row1 = (row1 + Size - 1) % Size;
                row2 = (row2 + Size - 1) % Size;
            }
            else
            {
                (column1, column2) = (column2, column1);
            }

            result.Append(matrix.GetLetter(row1, column1));
            result.Append(matrix.GetLetter(row2, column2));
        }

        return TextFilter.RestoreDecryptedText(result.ToString());
    }
}
