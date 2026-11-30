using System.Globalization;

namespace Infokom.Tools.Domain.Atomics
{
	public readonly record struct HexColor(byte Red, byte Green, byte Blue)
	{
	    public static HexColor Black => new(0, 0, 0);
	    public static HexColor White => new(255, 255, 255);

	    public static HexColor Parse(string value)
	    {
		   ArgumentException.ThrowIfNullOrWhiteSpace(value);
		   var hex = value.Trim().TrimStart('#');
		   if (hex.Length == 3 && hex.All(Uri.IsHexDigit))
		   {
			  hex = string.Concat(hex.Select(character => new string(character, 2)));
		   }

		   if (hex.Length != 6 || !hex.All(Uri.IsHexDigit))
		   {
			  throw new FormatException("Enter a 3- or 6-digit hexadecimal color, for example #3A7BD5.");
		   }

		   return new HexColor(
			  byte.Parse(hex.AsSpan(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture),
			  byte.Parse(hex.AsSpan(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture),
			  byte.Parse(hex.AsSpan(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
	    }

	    public override string ToString() => $"#{this.Red:X2}{this.Green:X2}{this.Blue:X2}";
	}
}
