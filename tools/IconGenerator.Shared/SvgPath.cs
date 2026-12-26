using System.Globalization;
using System.Text.RegularExpressions;

namespace IconGenerator.Shared;

public static class SvgPath
{
    private static readonly Regex Token = new(@"\G\s*([MmZzLlHhVvCcSsQqTtAa]|[-+]?(?:\d+\.?\d*|\.\d+)(?:[eE][-+]?\d+)?)", RegexOptions.CultureInvariant);

    public static void Validate(string path)
    {
        var position = 0;
        var command = '\0';
        var count = 0;
        var required = 0;
        var first = true;
        while (position < path.Length)
        {
            while (position < path.Length && (char.IsWhiteSpace(path[position]) || path[position] == ',')) position++;
            if (position == path.Length) break;
            var match = Token.Match(path, position);
            if (!match.Success) throw new InvalidDataException($"Invalid SVG path at position {position}.");
            var token = match.Groups[1].Value;
            position = match.Index + match.Length;
            if (token.Length == 1 && char.IsLetter(token[0]))
            {
                if (required != 0 && (count == 0 || count % required != 0))
                    throw new InvalidDataException("Incomplete SVG path command.");
                command = char.ToUpperInvariant(token[0]);
                if (first && command != 'M') throw new InvalidDataException("SVG path must begin with moveto.");
                first = false;
                count = 0;
                required = command switch
                {
                    'M' or 'L' or 'T' => 2,
                    'H' or 'V' => 1,
                    'C' => 6,
                    'S' or 'Q' => 4,
                    'A' => 7,
                    'Z' => 0,
                    _ => throw new InvalidDataException("Unsupported SVG path command.")
                };
            }
            else
            {
                if (required == 0 || !double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) || !double.IsFinite(value))
                    throw new InvalidDataException("Invalid SVG path parameter.");
                count++;
            }
        }
        if (first || (required != 0 && (count == 0 || count % required != 0)))
            throw new InvalidDataException("Empty or incomplete SVG path.");
    }
}
