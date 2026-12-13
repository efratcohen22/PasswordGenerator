using PasswordGeneratorNew;
using Xunit;

namespace PasswordGenerator.Tests;

public class PasswordServiceTests
{
    private readonly PasswordService _service = new();

    [Theory]
    [InlineData(4)]
    [InlineData(12)]
    [InlineData(128)]
    public void Password_has_the_requested_length(int length)
    {
        var password = _service.GeneratePassword(new PasswordOptions { Length = length });

        Assert.Equal(length, password.Length);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(129)]
    public void Length_outside_the_limits_is_rejected(int length)
    {
        var options = new PasswordOptions { Length = length };

        Assert.Throws<ArgumentException>(() => _service.GeneratePassword(options));
    }

    [Fact]
    public void At_least_one_character_type_is_required()
    {
        var options = new PasswordOptions
        {
            IncludeUppercase = false,
            IncludeLowercase = false,
            IncludeNumbers = false,
            IncludeSymbols = false
        };

        Assert.Throws<ArgumentException>(() => _service.GeneratePassword(options));
    }

    // The shortest password is the hardest case: four characters, four required types.
    // Repeated because the output is random.
    [Fact]
    public void Every_selected_type_appears_even_in_the_shortest_password()
    {
        var options = new PasswordOptions { Length = 4, IncludeSymbols = true };

        foreach (var password in _service.GenerateMultiplePasswords(options, 200))
        {
            Assert.Contains(password, char.IsUpper);
            Assert.Contains(password, char.IsLower);
            Assert.Contains(password, char.IsDigit);
            Assert.Contains(password, c => !char.IsLetterOrDigit(c));
        }
    }

    [Fact]
    public void Look_alike_characters_are_left_out_on_request()
    {
        var options = new PasswordOptions { Length = 128, AvoidSimilarCharacters = true };

        foreach (var password in _service.GenerateMultiplePasswords(options, 50))
            Assert.DoesNotContain(password, c => "0Oo1lI".Contains(c));
    }

    [Theory]
    [InlineData("", PasswordStrength.VeryWeak)]
    [InlineData("aaaa", PasswordStrength.VeryWeak)]
    [InlineData("Abcdefgh1234!xyz", PasswordStrength.VeryStrong)]
    public void Strength_reflects_length_and_variety(string password, PasswordStrength expected)
    {
        Assert.Equal(expected, _service.CalculatePasswordStrength(password));
    }
}
