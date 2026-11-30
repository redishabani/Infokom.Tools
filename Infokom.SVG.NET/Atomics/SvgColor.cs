namespace Infokom.SVG.NET.Atomics
{
	public readonly record struct SvgColor(
    byte R,
    byte G,
    byte B)
	{
		public override string ToString()
		    => $"#{this.R:X2}{this.G:X2}{this.B:X2}";

		public static SvgColor Parse(string text)
		{
			if (!TryParse(text, out SvgColor color))
				throw new FormatException($"Invalid SVG color: '{text}'.");

			return color;
		}

		public static bool TryParse(
		    string? text,
		    out SvgColor color)
		{
			color = default;

			if (string.IsNullOrWhiteSpace(text))
				return false;

			text = text.Trim();

			if (text.StartsWith('#'))
				text = text[1..];

			if (text.Length == 3)
			{
				text = string.Concat(
				    text[0], text[0],
				    text[1], text[1],
				    text[2], text[2]);
			}

			if (text.Length != 6)
				return false;

			if (!byte.TryParse(text[..2],
				   System.Globalization.NumberStyles.HexNumber,
				   null, out byte r)
			    || !byte.TryParse(text[2..4],
				   System.Globalization.NumberStyles.HexNumber,
				   null, out byte g)
			    || !byte.TryParse(text[4..6],
				   System.Globalization.NumberStyles.HexNumber,
				   null, out byte b))
			{
				return false;
			}

			color = new SvgColor(r, g, b);
			return true;
		}

		public static SvgColor Black => new(0, 0, 0);
		public static SvgColor White => new(255, 255, 255);
		public static SvgColor Red => new(255, 0, 0);
		public static SvgColor Green => new(0, 128, 0);
		public static SvgColor Blue => new(0, 0, 255);
		public static SvgColor Yellow => new(255, 255, 0);
		public static SvgColor Cyan => new(0, 255, 255);
		public static SvgColor Magenta => new(255, 0, 255);
		public static SvgColor Gray => new(128, 128, 128);
		public static SvgColor Orange => new(255, 165, 0);
		public static SvgColor Purple => new(128, 0, 128);
		public static SvgColor Transparent => new(0, 0, 0);

		public static SvgColor FromRgb(byte r, byte g, byte b)
		    => new(r, g, b);
	}
}
