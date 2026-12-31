using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Collections.Frozen;
using System.Text.Json;

namespace Budneto.Api.Persistence.Converters;

public sealed class SnakeCaseStringEnumConverter<TEnum> : ValueConverter<TEnum, string> where TEnum : struct, Enum
{
    private static readonly FrozenDictionary<TEnum, string> ToDbMap;
    private static readonly FrozenDictionary<string, TEnum> FromDbMap;

    static SnakeCaseStringEnumConverter()
    {
        var values = Enum.GetValues<TEnum>()
            .Select(
                v => new
                {
                    enumValue = v,
                    stringValue = JsonNamingPolicy.SnakeCaseLower.ConvertName(v.ToString())
                }
            ).ToArray();

        ToDbMap = values.ToFrozenDictionary
        (
            v => v.enumValue,
            v => v.stringValue
        );

        FromDbMap = values.ToFrozenDictionary
        (
            v => v.stringValue,
            v => v.enumValue
        );
    }

    public SnakeCaseStringEnumConverter() : base(v => ConvertToDb(v), v => ConvertFromDb(v)) { }

    private static string ConvertToDb(TEnum enumValue) => ToDbMap[enumValue];
    private static TEnum ConvertFromDb(string dbValue) => FromDbMap[dbValue];
}
