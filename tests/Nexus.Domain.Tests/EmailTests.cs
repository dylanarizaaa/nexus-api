using Nexus.Domain.Common;
using Nexus.Domain.Students;

namespace Nexus.Domain.Tests;

public sealed class EmailTests
{
    [Fact]
    public void Create_trims_and_normalizes_to_lower_case()
    {
        Email.Create("  Ana.Perez@Example.COM ").Value.ShouldBe("ana.perez@example.com");
    }

    [Fact]
    public void Emails_with_same_value_are_equal()
    {
        Email.Create("ANA@example.com").ShouldBe(Email.Create("ana@example.com"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("ana")]
    [InlineData("ana@")]
    [InlineData("ana@example")]
    [InlineData("ana perez@example.com")]
    public void Create_rejects_invalid_values(string? value)
    {
        Email.IsValid(value).ShouldBeFalse();
        Should.Throw<DomainException>(() => Email.Create(value)).Code.ShouldBe(StudentErrors.InvalidEmailCode);
    }

    [Fact]
    public void Create_rejects_values_longer_than_the_maximum()
    {
        var value = new string('a', Email.MaxLength) + "@example.com";

        Email.IsValid(value).ShouldBeFalse();
    }
}