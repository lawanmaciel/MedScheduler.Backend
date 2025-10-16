using System.Text.RegularExpressions;

namespace MedScheduler.Domain.ValueObjects;

public record Crm
{
    private static readonly Regex CrmRegex = new(@"^\d{4,6}$", RegexOptions.Compiled);

    public string Value { get; }

    public Crm(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("CRM não pode ser vazio.", nameof(value));

        var cleanValue = Regex.Replace(value, @"\D", "");

        if (!CrmRegex.IsMatch(cleanValue))
            throw new ArgumentException("CRM deve conter entre 4 e 6 dígitos.", nameof(value));

        Value = cleanValue;
    }

    public static implicit operator string(Crm crm) => crm.Value;
    public static implicit operator Crm(string value) => new(value);

    public override string ToString() => Value;
}
