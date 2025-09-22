using System.Data;
using Dapper;
using JobAppTracker.Models;

namespace JobAppTracker.Data;

// Maps DateOnly <-> DATE/DATETIME
public sealed class DateOnlyTypeHandler : SqlMapper.TypeHandler<DateOnly>
{
    public override void SetValue(IDbDataParameter parameter, DateOnly value)
        => parameter.Value = value.ToDateTime(TimeOnly.MinValue);

    public override DateOnly Parse(object value)
        => value switch
        {
            DateTime dt => DateOnly.FromDateTime(dt),
            string s    => DateOnly.Parse(s),
            _           => throw new DataException($"Cannot convert {value.GetType()} to DateOnly")
        };
}

// Maps enum <-> string (e.g., "Applied", "Interview", etc.)
public sealed class EnumStringTypeHandler<TEnum> : SqlMapper.TypeHandler<TEnum>
    where TEnum : struct, Enum
{
    public override void SetValue(IDbDataParameter parameter, TEnum value)
        => parameter.Value = value.ToString();

    public override TEnum Parse(object value)
    {
        var s = value?.ToString() ?? throw new DataException("Null enum db value");
        if (Enum.TryParse<TEnum>(s, ignoreCase: true, out var result))
            return result;
        throw new DataException($"Cannot parse '{s}' to {typeof(TEnum).Name}");
    }
}