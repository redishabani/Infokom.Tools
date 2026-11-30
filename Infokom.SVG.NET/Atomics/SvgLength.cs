using System.Globalization;
using System.Text.RegularExpressions;

namespace Infokom.SVG.NET.Atomics
{
	public readonly record struct SvgLength
	{
		private static readonly CultureInfo Culture =
		    CultureInfo.InvariantCulture;

		private static readonly Regex Parser = new(
		    @"^([+-]?(?:\d+(?:\.\d*)?|\.\d+)(?:[eE][+-]?\d+)?)([a-zA-Z%]*)$",
		    RegexOptions.Compiled | RegexOptions.CultureInvariant);

		public double Value { get; }
		public SvgUnit Unit { get; }

		public SvgLength(double value, SvgUnit unit = SvgUnit.User)
		{
			if (!double.IsFinite(value))
				throw new ArgumentOutOfRangeException(nameof(value));

			if (!Enum.IsDefined(unit))
				throw new ArgumentOutOfRangeException(nameof(unit));

			this.Value = value;
			this.Unit = unit;
		}

		public override string ToString()
		{
			string value = this.Value.ToString("G", Culture);

			string suffix = this.Unit switch
			{
				SvgUnit.User => "",
				SvgUnit.Px => "px",
				SvgUnit.Em => "em",
				SvgUnit.Ex => "ex",
				SvgUnit.In => "in",
				SvgUnit.Cm => "cm",
				SvgUnit.Mm => "mm",
				SvgUnit.Pt => "pt",
				SvgUnit.Pc => "pc",
				SvgUnit.Percent => "%",

				_ => throw new ArgumentOutOfRangeException(nameof(this.Unit))
			};

			return value + suffix;
		}

		public static SvgLength Parse(string text)
		{
			ArgumentNullException.ThrowIfNull(text);

			if (!TryParse(text, out SvgLength result))
				throw new FormatException($"Invalid SVG length: '{text}'.");

			return result;
		}

		public static bool TryParse(
		    string? text,
		    out SvgLength result)
		{
			result = default;

			if (string.IsNullOrWhiteSpace(text))
				return false;

			Match match = Parser.Match(text.Trim());

			if (!match.Success)
				return false;

			if (!double.TryParse(
				   match.Groups[1].Value,
				   NumberStyles.Float,
				   Culture,
				   out double value)
			    || !double.IsFinite(value))
			{
				return false;
			}

			if (!TryParseUnit(match.Groups[2].Value, out SvgUnit unit))
				return false;

			result = new SvgLength(value, unit);
			return true;
		}

		private static bool TryParseUnit(
		    string suffix,
		    out SvgUnit unit)
		{
			unit = suffix.ToLowerInvariant() switch
			{
				"" => SvgUnit.User,
				"px" => SvgUnit.Px,
				"em" => SvgUnit.Em,
				"ex" => SvgUnit.Ex,
				"in" => SvgUnit.In,
				"cm" => SvgUnit.Cm,
				"mm" => SvgUnit.Mm,
				"pt" => SvgUnit.Pt,
				"pc" => SvgUnit.Pc,
				"%" => SvgUnit.Percent,

				_ => (SvgUnit)(-1)
			};

			return Enum.IsDefined(unit);
		}

		public SvgLength ConvertTo(SvgUnit target)
		{
			if (this.Unit == target)
				return this;

			if (!IsAbsolute(this.Unit) || !IsAbsolute(target))
				throw new InvalidOperationException(
				    $"Cannot convert {this.Unit} to {target} without context.");

			double pixels = this.Value * ToPixels(this.Unit);
			double converted = pixels / ToPixels(target);

			return new SvgLength(converted, target);
		}

		private static bool IsAbsolute(SvgUnit unit)
		{
			return unit is
			    SvgUnit.Px or
			    SvgUnit.In or
			    SvgUnit.Cm or
			    SvgUnit.Mm or
			    SvgUnit.Pt or
			    SvgUnit.Pc;
		}

		private static double ToPixels(SvgUnit unit)
		{
			return unit switch
			{
				SvgUnit.Px => 1.0,
				SvgUnit.In => 96.0,
				SvgUnit.Cm => 96.0 / 2.54,
				SvgUnit.Mm => 96.0 / 25.4,
				SvgUnit.Pt => 96.0 / 72.0,
				SvgUnit.Pc => 16.0,

				_ => throw new InvalidOperationException(
				    $"Unit {unit} is not an absolute unit.")
			};
		}

		public static implicit operator SvgLength(double value)
		    => new(value);

		public static implicit operator SvgLength(int value)
		    => new(value);
	}
}
