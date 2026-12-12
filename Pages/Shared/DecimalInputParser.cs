using System.Globalization;
using System.Text.RegularExpressions;

namespace Obligatorio.Pages.Shared;

public static class DecimalInputParser
{
    private static readonly Regex InvariantDecimal = new(
        @"^-?(?:\d+|\d{1,3}(?:,\d{3})+)\.\d{1,2}$",
        RegexOptions.CultureInvariant);

    public static bool TryParse(string input, CultureInfo culture, out decimal value)
    {
        var trimmedInput = input.Trim();
        if (InvariantDecimal.IsMatch(trimmedInput))
        {
            return decimal.TryParse(
                trimmedInput.Replace(",", string.Empty),
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out value);
        }

        return decimal.TryParse(input, NumberStyles.Number, culture, out value);
    }
}
