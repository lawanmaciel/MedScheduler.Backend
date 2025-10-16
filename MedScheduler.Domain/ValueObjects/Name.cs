using System.Text.RegularExpressions;

namespace MedScheduler.Domain.ValueObjects;

public record Name
{
    private static readonly Regex NameRegex = new(@"^[a-zA-ZÀ-ÿ\s]{2,100}$", RegexOptions.Compiled);

    public string Value { get; }

    public Name(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Nome não pode ser vazio.", nameof(value));

        var trimmedValue = value.Trim();

        if (trimmedValue.Length < 2)
            throw new ArgumentException("Nome deve ter pelo menos 2 caracteres.", nameof(value));

        if (trimmedValue.Length > 100)
            throw new ArgumentException("Nome deve ter no máximo 100 caracteres.", nameof(value));

        if (!NameRegex.IsMatch(trimmedValue))
            throw new ArgumentException("Nome contém caracteres inválidos.", nameof(value));

        Value = trimmedValue;
    }

    public static implicit operator string(Name name) => name.Value;
    public static implicit operator Name(string value) => new(value);

    public override string ToString() => Value;
}
