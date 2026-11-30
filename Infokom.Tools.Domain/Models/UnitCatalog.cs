using Infokom.Tools.Domain.Atomics;
using Infokom.Tools.Domain.Records;

namespace Infokom.Tools.Domain.Models
{
	public static class UnitCatalog
	{
	    public static IReadOnlyList<UnitDefinition<LengthUnit>> Length { get; } =
	    [
		   new(LengthUnit.Meter, "Meter", "m", "The SI base unit of length.", 1m),
		   new(LengthUnit.Kilometer, "Kilometer", "km", "1,000 meters.", 1_000m),
		   new(LengthUnit.Centimeter, "Centimeter", "cm", "One hundredth of a meter.", 0.01m),
		   new(LengthUnit.Millimeter, "Millimeter", "mm", "One thousandth of a meter.", 0.001m),
		   new(LengthUnit.Micrometer, "Micrometer", "µm", "One millionth of a meter.", 0.000001m),
		   new(LengthUnit.Mile, "Mile", "mi", "The international mile: 1,609.344 meters.", 1_609.344m),
		   new(LengthUnit.Yard, "Yard", "yd", "Three international feet.", 0.9144m),
		   new(LengthUnit.Foot, "Foot", "ft", "The international foot: 0.3048 meters.", 0.3048m),
		   new(LengthUnit.Inch, "Inch", "in", "The international inch: 0.0254 meters.", 0.0254m)
	    ];

	    public static IReadOnlyList<UnitDefinition<AreaUnit>> Area { get; } =
	    [
		   new(AreaUnit.SquareMeter, "Square meter", "m²", "One meter multiplied by one meter.", 1m),
		   new(AreaUnit.SquareKilometer, "Square kilometer", "km²", "One million square meters.", 1_000_000m),
		   new(AreaUnit.Hectare, "Hectare", "ha", "10,000 square meters.", 10_000m),
		   new(AreaUnit.SquareCentimeter, "Square centimeter", "cm²", "One ten-thousandth of a square meter.", 0.0001m),
		   new(AreaUnit.SquareFoot, "Square foot", "ft²", "0.09290304 square meters.", 0.09290304m),
		   new(AreaUnit.Acre, "Acre", "ac", "4,046.8564224 square meters.", 4_046.8564224m)
	    ];

	    public static IReadOnlyList<UnitDefinition<VolumeUnit>> Volume { get; } =
	    [
		   new(VolumeUnit.Liter, "Liter", "L", "One cubic decimeter.", 1m),
		   new(VolumeUnit.Milliliter, "Milliliter", "mL", "One thousandth of a liter.", 0.001m),
		   new(VolumeUnit.CubicMeter, "Cubic meter", "m³", "One thousand liters.", 1_000m),
		   new(VolumeUnit.UsGallon, "US gallon", "US gal", "3.785411784 liters.", 3.785411784m),
		   new(VolumeUnit.UsFluidOunce, "US fluid ounce", "US fl oz", "0.0295735295625 liters.", 0.0295735295625m)
	    ];

	    public static IReadOnlyList<UnitDefinition<SpeedUnit>> Speed { get; } =
	    [
		   new(SpeedUnit.MeterPerSecond, "Meter per second", "m/s", "The SI unit of speed.", 1m),
		   new(SpeedUnit.KilometerPerHour, "Kilometer per hour", "km/h", "One kilometer traveled in one hour.", 1m / 3.6m),
		   new(SpeedUnit.MilePerHour, "Mile per hour", "mph", "One international mile traveled in one hour.", 0.44704m),
		   new(SpeedUnit.FootPerSecond, "Foot per second", "ft/s", "One international foot traveled in one second.", 0.3048m),
		   new(SpeedUnit.Knot, "Knot", "kn", "One nautical mile traveled in one hour.", 1_852m / 3_600m)
	    ];

	    public static IReadOnlyList<UnitDefinition<MassUnit>> Mass { get; } =
	    [
		   new(MassUnit.Kilogram, "Kilogram", "kg", "The SI base unit of mass.", 1m),
		   new(MassUnit.Gram, "Gram", "g", "One thousandth of a kilogram.", 0.001m),
		   new(MassUnit.Milligram, "Milligram", "mg", "One millionth of a kilogram.", 0.000001m),
		   new(MassUnit.MetricTonne, "Metric tonne", "t", "1,000 kilograms.", 1_000m),
		   new(MassUnit.Pound, "Pound", "lb", "The international avoirdupois pound.", 0.45359237m),
		   new(MassUnit.Ounce, "Ounce", "oz", "One sixteenth of an avoirdupois pound.", 0.028349523125m)
	    ];
	}
}
