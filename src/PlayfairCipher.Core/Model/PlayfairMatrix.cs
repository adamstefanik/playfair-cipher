using PlayfairCipher.Core.Services;

namespace PlayfairCipher.Core.Model;

/// <summary>Šifrovacia tabuľka 5x5: najprv písmená kľúča bez opakovania, potom zvyšok abecedy.</summary>
public class PlayfairMatrix
{
    public const int Size = 5;

    private const string CzechAlphabet = "ABCDEFGHIJKLMNOPQRSTUVXYZ";
    private const string EnglishAlphabet = "ABCDEFGHIKLMNOPQRSTUVWXYZ";

    public PlayfairMatrix(string key, AlphabetMode mode)
    {
        string filteredKey = TextFilter.FilterKey(key, mode);
        if (filteredKey == "")
        {
            throw new ArgumentException("Key must contain at least one letter.");
        }

        string alphabet = mode == AlphabetMode.Czech ? CzechAlphabet : EnglishAlphabet;

        // Distinct ponechá prvý výskyt každého písmena, takže poradie z kľúča sa zachová.
        Letters = string.Concat((filteredKey + alphabet).Distinct());
    }

    /// <summary>Všetkých 25 písmen tabuľky zapísaných po riadkoch.</summary>
    public string Letters { get; }

    public char GetLetter(int row, int column) => Letters[row * Size + column];

    public (int Row, int Column) FindPosition(char letter)
    {
        int index = Letters.IndexOf(letter);
        if (index < 0)
        {
            throw new ArgumentException($"Character '{letter}' is not in the table.");
        }
        return (index / Size, index % Size);
    }
}
