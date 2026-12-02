using System.Globalization;
using System.Text;
using PlayfairCipher.Core.Model;

namespace PlayfairCipher.Core.Services;

/// <summary>Pripraví text a kľúč na šifrovanie a po dešifrovaní obnoví medzery a číslice.</summary>
public static class TextFilter
{
    private const string SpaceMarker = "XMEZERAX";

    // Index v poli = hodnota číslice. Značky nesmú obsahovať J ani W, preto IEDNA namiesto JEDNA.
    private static readonly string[] DigitMarkers =
    {
        "XNULAX", "XIEDNAX", "XDVAX", "XTRIX", "XCTYRIX",
        "XPETX", "XSESTX", "XSEDMX", "XOSMX", "XDEVETX"
    };

    /// <summary>V kľúči ponechá iba písmená. Medzery a číslice v tabuľke nemajú význam.</summary>
    public static string FilterKey(string key, AlphabetMode mode)
    {
        return string.Concat(Normalize(key, mode).Where(char.IsAsciiLetterUpper));
    }

    public static string FilterForEncryption(string text, AlphabetMode mode)
    {
        var result = new StringBuilder();

        foreach (char c in Normalize(text, mode))
        {
            if (c == ' ')
            {
                result.Append(SpaceMarker);
            }
            else if (char.IsAsciiDigit(c))
            {
                result.Append(DigitMarkers[c - '0']);
            }
            else if (char.IsAsciiLetterUpper(c))
            {
                result.Append(c);
            }
        }

        return result.ToString();
    }

    /// <summary>Obnoví medzery a číslice a vynechá výplne, ktoré pridal BigramParser.</summary>
    public static string RestoreDecryptedText(string decryptedText)
    {
        if (string.IsNullOrEmpty(decryptedText))
        {
            return string.Empty;
        }

        var result = new StringBuilder();
        int position = 0;

        // Značky majú prednosť pred výplňou: X na ich okraji sa nesmie vynechať.
        while (position < decryptedText.Length)
        {
            if (StartsWithAt(decryptedText, position, SpaceMarker))
            {
                result.Append(' ');
                position += SpaceMarker.Length;
                continue;
            }

            int digit = FindDigitAt(decryptedText, position);
            if (digit >= 0)
            {
                result.Append(digit);
                position += DigitMarkers[digit].Length;
                continue;
            }

            if (!IsFiller(decryptedText, position))
            {
                result.Append(decryptedText[position]);
            }
            position++;
        }

        return result.ToString();
    }

    // Výplň je vždy druhé písmeno dvojice a stojí medzi rovnakými písmenami alebo na konci textu.
    private static bool IsFiller(string text, int position)
    {
        bool isSecondInPair = position % 2 == 1;
        if (!isSecondInPair || text[position] != BigramParser.GetFiller(text[position - 1]))
        {
            return false;
        }

        bool isLast = position == text.Length - 1;
        return isLast || text[position - 1] == text[position + 1];
    }

    // Vráti číslicu, ktorej značka začína na danej pozícii, alebo -1.
    private static int FindDigitAt(string text, int position)
    {
        for (int digit = 0; digit < DigitMarkers.Length; digit++)
        {
            if (StartsWithAt(text, position, DigitMarkers[digit]))
            {
                return digit;
            }
        }
        return -1;
    }

    private static bool StartsWithAt(string text, int position, string marker)
    {
        return string.CompareOrdinal(text, position, marker, 0, marker.Length) == 0;
    }

    // Odstráni diakritiku, prevedie na veľké písmená a zlúči písmeno, ktoré v tabuľke chýba.
    private static string Normalize(string text, AlphabetMode mode)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        // FormD rozloží znak na základné písmeno a diakritické znamienko (č -> c + ˇ).
        var result = new StringBuilder();
        foreach (char c in text.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            {
                result.Append(c);
            }
        }

        string upperText = result.ToString().ToUpperInvariant();
        return mode == AlphabetMode.Czech ? upperText.Replace('W', 'V') : upperText.Replace('J', 'I');
    }
}
