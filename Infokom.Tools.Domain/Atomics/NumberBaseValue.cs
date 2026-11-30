using System.Numerics;
using System.Runtime.Serialization;

namespace Infokom.Tools.Domain.Atomics
{
	
	public readonly record struct NumberBaseValue(BigInteger Value, NumberBase Base)
	{
	    public override string ToString() => this.Format(this.Base);

	    public string Format(NumberBase numberBase)
	    {
	        if (!Enum.IsDefined(numberBase))
	        {
	            throw new ArgumentOutOfRangeException(nameof(numberBase), numberBase, "Unsupported number base.");
	        }

	        if (numberBase == NumberBase.Decimal)
	        {
	            return this.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
	        }

	        const string digits = "0123456789ABCDEF";
	        if (this.Value.IsZero)
	        {
	            return "0";
	        }

	        var radix = (int)numberBase;
	        var magnitude = BigInteger.Abs(this.Value);
	        var result = new List<char>();
	        while (magnitude > BigInteger.Zero)
	        {
	            magnitude = BigInteger.DivRem(magnitude, radix, out var remainder);
	            result.Add(digits[(int)remainder]);
	        }

	        if (this.Value.Sign < 0)
	        {
	            result.Add('-');
	        }

	        result.Reverse();
	        return new string(result.ToArray());
	    }

	    public static NumberBaseValue Parse(string digits, NumberBase numberBase)
	    {
		   ArgumentException.ThrowIfNullOrWhiteSpace(digits);
		   if (!Enum.IsDefined(numberBase))
		   {
			  throw new ArgumentOutOfRangeException(nameof(numberBase), numberBase, "Unsupported number base.");
		   }

		   var text = digits.Trim().Replace("_", "", StringComparison.Ordinal);
		   var negative = text.StartsWith('-');
		   if (negative || text.StartsWith('+'))
		   {
			  text = text[1..];
		   }

		   if (numberBase == NumberBase.Hexadecimal && text.StartsWith("0x", StringComparison.OrdinalIgnoreCase) ||
			  numberBase == NumberBase.Binary && text.StartsWith("0b", StringComparison.OrdinalIgnoreCase))
		   {
			  text = text[2..];
		   }

		   if (text.Length == 0)
		   {
			  throw new FormatException("Enter an integer in the selected input base.");
		   }

		   var radix = (int)numberBase;
		   var result = BigInteger.Zero;
		   foreach (var character in text)
		   {
			  var digit = char.IsAsciiDigit(character) ? character - '0' : char.ToUpperInvariant(character) - 'A' + 10;
			  if (digit < 0 || digit >= radix)
			  {
				 throw new FormatException($"'{character}' is not a valid digit in base {radix}.");
			  }

			  result = result * radix + digit;
		   }

		   return new NumberBaseValue(negative ? -result : result, numberBase);
	    }
	}
}
