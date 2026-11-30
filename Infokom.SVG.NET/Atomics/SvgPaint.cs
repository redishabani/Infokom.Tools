using System.Drawing;

namespace Infokom.SVG.NET.Atomics
{
	public readonly record struct SvgPaint
	{
		public SvgPaintKind Kind { get; }
		public SvgColor Color { get; }

		private SvgPaint(SvgPaintKind kind, SvgColor color = default)
		{
			this.Kind = kind;
			this.Color = color;
		}

		public static SvgPaint None => new(SvgPaintKind.None);

		public static SvgPaint CurrentColor => new(SvgPaintKind.CurrentColor);

		public static SvgPaint FromColor(SvgColor color) => new(SvgPaintKind.Color, color);

		public override string ToString() => this.Kind switch
		{
			SvgPaintKind.None => "none",
			SvgPaintKind.CurrentColor => "currentColor",
			SvgPaintKind.Color => this.Color.ToString(),

			_ => throw new ArgumentOutOfRangeException(nameof(this.Kind))
		};

		public static implicit operator SvgPaint(SvgColor color)
		    => FromColor(color);
	}
}
