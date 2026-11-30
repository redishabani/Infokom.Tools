using System.Globalization;

namespace Infokom.SVG.NET.Atomics
{
	public readonly record struct SvgOpacity
	{
		public double Value { get; }

		public SvgOpacity(double value)
		{
			if (!double.IsFinite(value) || value is < 0 or > 1)
				throw new ArgumentOutOfRangeException(nameof(value));

			this.Value = value;
		}

		public override string ToString()
		    => this.Value.ToString("G", CultureInfo.InvariantCulture);

		public static SvgOpacity Opaque => new(1);
		public static SvgOpacity Transparent => new(0);

		public static implicit operator SvgOpacity(double value)
		    => new(value);

		public static implicit operator SvgOpacity(float value)
		    => new(value);
	}
}
