using System.Security.Cryptography;
using System.Text;

namespace PasswordGeneratorNew;

public class PasswordService
{
    private const string UPPERCASE_CHARS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string LOWERCASE_CHARS = "abcdefghijklmnopqrstuvwxyz";
    private const string NUMBER_CHARS = "0123456789";
    private const string SYMBOL_CHARS = "!@#$%^&*()_+-=[]{}|;:,.<>?";
    private const string SIMILAR_CHARS = "0Oo1lI";

    private readonly Random random;

    public PasswordService()
    {
        using var rng = RandomNumberGenerator.Create();
        byte[] bytes = new byte[4];
        rng.GetBytes(bytes);
        random = new Random(BitConverter.ToInt32(bytes, 0));
    }

    public string GeneratePassword(PasswordOptions options)
    {
        ValidateOptions(options);
        string availableChars = BuildCharacterSet(options);
        
        if (string.IsNullOrEmpty(availableChars))
            throw new InvalidOperationException("יש לבחור לפחות סוג אחד של תווים");

        return GeneratePasswordFromCharset(availableChars, options);
    }

    public List<string> GenerateMultiplePasswords(PasswordOptions options, int count)
    {
        var passwords = new List<string>();
        for (int i = 0; i < count; i++)
            passwords.Add(GeneratePassword(options));
        return passwords;
    }

    private void ValidateOptions(PasswordOptions options)
    {
        if (options.Length < 4)
            throw new ArgumentException("אורך הסיסמה חייב להיות לפחות 4 תווים");
        if (options.Length > 128)
            throw new ArgumentException("אורך הסיסמה לא יכול להיות יותר מ-128 תווים");
        if (!options.IncludeUppercase && !options.IncludeLowercase && !options.IncludeNumbers && !options.IncludeSymbols)
            throw new ArgumentException("יש לבחור לפחות סוג אחד של תווים");
    }

    private string BuildCharacterSet(PasswordOptions options)
    {
        var charset = new StringBuilder();
        if (options.IncludeUppercase) charset.Append(UPPERCASE_CHARS);
        if (options.IncludeLowercase) charset.Append(LOWERCASE_CHARS);
        if (options.IncludeNumbers) charset.Append(NUMBER_CHARS);
        if (options.IncludeSymbols) charset.Append(SYMBOL_CHARS);

        string result = charset.ToString();
        if (options.AvoidSimilarCharacters)
            result = RemoveSimilarCharacters(result);
        return result;
    }

    private string RemoveSimilarCharacters(string charset)
    {
        var filtered = new StringBuilder();
        foreach (char c in charset)
            if (!SIMILAR_CHARS.Contains(c))
                filtered.Append(c);
        return filtered.ToString();
    }

    private string GeneratePasswordFromCharset(string charset, PasswordOptions options)
    {
        var password = new StringBuilder();
        var requiredChars = new List<char>();

        if (options.IncludeUppercase)
        {
            var chars = GetFilteredChars(UPPERCASE_CHARS, options.AvoidSimilarCharacters);
            if (!string.IsNullOrEmpty(chars))
                requiredChars.Add(chars[random.Next(chars.Length)]);
        }

        if (options.IncludeLowercase)
        {
            var chars = GetFilteredChars(LOWERCASE_CHARS, options.AvoidSimilarCharacters);
            if (!string.IsNullOrEmpty(chars))
                requiredChars.Add(chars[random.Next(chars.Length)]);
        }

        if (options.IncludeNumbers)
        {
            var chars = GetFilteredChars(NUMBER_CHARS, options.AvoidSimilarCharacters);
            if (!string.IsNullOrEmpty(chars))
                requiredChars.Add(chars[random.Next(chars.Length)]);
        }

        if (options.IncludeSymbols)
        {
            var chars = GetFilteredChars(SYMBOL_CHARS, options.AvoidSimilarCharacters);
            if (!string.IsNullOrEmpty(chars))
                requiredChars.Add(chars[random.Next(chars.Length)]);
        }

        foreach (char c in requiredChars)
            password.Append(c);

        while (password.Length < options.Length)
            password.Append(charset[random.Next(charset.Length)]);

        return ShufflePassword(password.ToString());
    }

    private string GetFilteredChars(string original, bool avoidSimilar)
    {
        return avoidSimilar ? RemoveSimilarCharacters(original) : original;
    }

    private string ShufflePassword(string password)
    {
        var array = password.ToCharArray();
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (array[i], array[j]) = (array[j], array[i]);
        }
        return new string(array);
    }

    public PasswordStrength CalculatePasswordStrength(string password)
    {
        if (string.IsNullOrEmpty(password))
            return PasswordStrength.VeryWeak;

        int score = 0;
        if (password.Length >= 8) score++;
        if (password.Length >= 12) score++;
        if (password.Length >= 16) score++;
        if (password.Any(char.IsUpper)) score++;
        if (password.Any(char.IsLower)) score++;
        if (password.Any(char.IsDigit)) score++;
        if (password.Any(c => SYMBOL_CHARS.Contains(c))) score++;

        var uniqueChars = password.Distinct().Count();
        if (uniqueChars >= password.Length * 0.7) score++;

        return score switch
        {
            <= 2 => PasswordStrength.VeryWeak,
            3 => PasswordStrength.Weak,
            4 => PasswordStrength.Medium,
            5 => PasswordStrength.Strong,
            _ => PasswordStrength.VeryStrong
        };
    }
}
