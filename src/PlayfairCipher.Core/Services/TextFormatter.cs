using System.Text;

namespace PlayfairCipher.Core.Services;

public static class TextFormatter
{
    /// <summary>Rozdelí text na skupiny znakov oddelené medzerou.</summary>
    public static string FormatIntoBlocks(string text, int blockSize = 5)
    {
        if (blockSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(blockSize), "Block size must be greater than 0.");
        }

        string compactText = RemoveWhitespace(text);
        var result = new StringBuilder();

        for (int i = 0; i < compactText.Length; i++)
        {
            if (i > 0 && i % blockSize == 0)
            {
                result.Append(' ');
            }
            result.Append(compactText[i]);
        }

        return result.ToString();
    }

    public static string RemoveWhitespace(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        var result = new StringBuilder();
        foreach (char c in text)
        {
            if (!char.IsWhiteSpace(c))
            {
                result.Append(c);
            }
        }
        return result.ToString();
    }
}
