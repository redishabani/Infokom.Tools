using Infokom.SVG.NET.Atomics;

using System.Globalization;

namespace Infokom.SVG.NET.Attributes
{
	public readonly record struct SvgTransform
	{
		private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

		public SvgTransformKind Kind { get; }
		public double A { get; }
		public double B { get; }
		public double C { get; }
		public double D { get; }
		public double E { get; }
		public double F { get; }

		private SvgTransform(SvgTransformKind kind, double a, double b = 0, double c = 0, double d = 0, double e = 0, double f = 0)
		{
			if (!double.IsFinite(a) || !double.IsFinite(b) || !double.IsFinite(c) || !double.IsFinite(d) || !double.IsFinite(e) || !double.IsFinite(f))
				throw new ArgumentOutOfRangeException(nameof(a), "Transform values must be finite.");

			this.Kind = kind;
			this.A = a; this.B = b; this.C = c; this.D = d; this.E = e; this.F = f;
		}

		public static SvgTransform Matrix(double a, double b, double c, double d, double e, double f) => new(SvgTransformKind.Matrix, a, b, c, d, e, f);

		public static SvgTransform Translate(double x, double y = 0) => new(SvgTransformKind.Translate, x, y);

		public static SvgTransform Scale(double x, double y) => new(SvgTransformKind.Scale, x, y);

		public static SvgTransform Scale(double uniform) => Scale(uniform, uniform);

		public static SvgTransform Rotate(double angle) => new(SvgTransformKind.Rotate, angle);

		public static SvgTransform Rotate(double angle, double cx, double cy) => new(SvgTransformKind.Rotate, angle, cx, cy);

		public static SvgTransform SkewX(double angle) => new(SvgTransformKind.SkewX, angle);

		public static SvgTransform SkewY(double angle) => new(SvgTransformKind.SkewY, angle);

		public override string ToString()
		{
			string N(double value) => value.ToString("G", Culture);

			return this.Kind switch
			{
				SvgTransformKind.Matrix => $"matrix({N(this.A)} {N(this.B)} {N(this.C)} {N(this.D)} {N(this.E)} {N(this.F)})",
				SvgTransformKind.Translate => $"translate({N(this.A)} {N(this.B)})",
				SvgTransformKind.Scale => $"scale({N(this.A)} {N(this.B)})",
				SvgTransformKind.Rotate when this.B == 0 && this.C == 0 => $"rotate({N(this.A)})",
				SvgTransformKind.Rotate => $"rotate({N(this.A)} {N(this.B)} {N(this.C)})",
				SvgTransformKind.SkewX => $"skewX({N(this.A)})",
				SvgTransformKind.SkewY => $"skewY({N(this.A)})",
				_ => throw new ArgumentOutOfRangeException(nameof(this.Kind))
			};
		}
	}
}
