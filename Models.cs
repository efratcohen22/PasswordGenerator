namespace PasswordGeneratorNew;

public class PasswordOptions
{
    public int Length { get; set; } = 12;
    public bool IncludeUppercase { get; set; } = true;
    public bool IncludeLowercase { get; set; } = true;
    public bool IncludeNumbers { get; set; } = true;
    public bool IncludeSymbols { get; set; } = false;
    public bool AvoidSimilarCharacters { get; set; } = false;

    public bool IsValid()
    {
        return Length >= 4 && Length <= 128 &&
               (IncludeUppercase || IncludeLowercase || IncludeNumbers || IncludeSymbols);
    }
}

public enum PasswordStrength
{
    VeryWeak = 0,
    Weak = 1,
    Medium = 2,
    Strong = 3,
    VeryStrong = 4
}
