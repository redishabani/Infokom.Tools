using Infokom.Tools.Application.Converters;
using Infokom.Tools.Domain.Atomics;
using Infokom.Tools.Domain.Records;

namespace Infokom.Tools.Infrastructure.Converters
{
	public sealed class ColorConverter : IColorConverter
	{
	    public ColorConversionResult Convert(HexColor color)
	    {
		   var red = color.Red / 255m;
		   var green = color.Green / 255m;
		   var blue = color.Blue / 255m;
		   var maximum = Math.Max(red, Math.Max(green, blue));
		   var minimum = Math.Min(red, Math.Min(green, blue));
		   var delta = maximum - minimum;
		   var lightness = (maximum + minimum) / 2m;
		   var saturation = delta == 0 ? 0 : delta / (1 - Math.Abs(2 * lightness - 1));
		   var hue = delta == 0 ? 0 : maximum == red
			  ? 60m * ((green - blue) / delta % 6)
			  : maximum == green
				 ? 60m * ((blue - red) / delta + 2)
				 : 60m * ((red - green) / delta + 4);
		   if (hue < 0)
		   {
			  hue += 360;
		   }

		   return new ColorConversionResult(color, new HslColor(decimal.Round(hue, 2), decimal.Round(saturation * 100, 2), decimal.Round(lightness * 100, 2)));
	    }
	}
}
