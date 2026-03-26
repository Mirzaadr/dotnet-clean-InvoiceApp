using InvoiceApp.Domain.Commons.Models;

namespace InvoiceApp.Domain.Users;

public sealed class RoleId : ValueObject
{
    public int Value { get; }

    private RoleId(int value) => Value = value;

    public static RoleId New() => new(Random.Shared.Next(int.MinValue, 0));

    public static RoleId Create(int value) => new(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();
}