using Microsoft.AspNetCore.Mvc.ApplicationModels;
using System.Text.RegularExpressions;

namespace SettingsManager.Api.Configurations;

internal sealed class KebabCaseParameterTransformer : IOutboundParameterTransformer
{
    public static RouteTokenTransformerConvention Convention => new(new KebabCaseParameterTransformer());

    private KebabCaseParameterTransformer()
    { }

    public string TransformOutbound(object? value)
    {
        if (value is string and { Length: > 0 } stringValue)
        {
            return Regex.Replace(
                input: stringValue,
                pattern: "([a-z])([A-Z])",
                replacement: "$1-$2",
                options: RegexOptions.Compiled,
                matchTimeout: TimeSpan.FromMicroseconds(100)).ToLower();
        }

        return string.Empty;
    }
}