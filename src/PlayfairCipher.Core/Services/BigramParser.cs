namespace PlayfairCipher.Core.Services;

public static class BigramParser
{
    private const char PrimaryFiller = 'X';
    private const char SecondaryFiller = 'Q';

    /// <summary>Rozdelí text na dvojice rôznych písmen. Rovnaké písmená oddelí a nepárny koniec doplní výplňou.</summary>
    public static List<string> ParseToBigrams(string filteredText)
    {
        var bigrams = new List<string>();
        int position = 0;

        while (position < filteredText.Length)
        {
            char first = filteredText[position];
            bool hasDifferentNext = position + 1 < filteredText.Length && filteredText[position + 1] != first;

            if (hasDifferentNext)
            {
                bigrams.Add($"{first}{filteredText[position + 1]}");
                position += 2;
            }
            else
            {
                // Druhé písmeno ostáva v texte a začne ďalšiu dvojicu.
                bigrams.Add($"{first}{GetFiller(first)}");
                position++;
            }
        }

        return bigrams;
    }

    // Písmeno X sa nedá doplniť znakom X (vznikla by znova rovnaká dvojica), preto je výplň iná.
    public static char GetFiller(char letter)
    {
        return letter == PrimaryFiller ? SecondaryFiller : PrimaryFiller;
    }
}
