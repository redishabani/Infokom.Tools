using Infokom.Tools.Application.Converters;
using Infokom.Tools.Domain.Atomics;

namespace Infokom.Tools.Infrastructure.Converters
{
	public sealed class TemperatureConverter : ITemperatureConverter
	{
	    public Temperature Convert(Temperature temperature, TemperatureUnit targetUnit)
	    {
		   ArgumentNullException.ThrowIfNull(temperature);
		   if (!Enum.IsDefined(temperature.Unit) || !Enum.IsDefined(targetUnit))
		   {
			  throw new ArgumentOutOfRangeException(nameof(targetUnit), "Select a supported temperature unit.");
		   }

		   var celsius = temperature.Unit switch
		   {
			  TemperatureUnit.Celsius => temperature.Value,
			  TemperatureUnit.Fahrenheit => (temperature.Value - 32m) * 5m / 9m,
			  TemperatureUnit.Kelvin => temperature.Value - 273.15m,
			  _ => throw new ArgumentOutOfRangeException(nameof(temperature))
		   };

		   if (celsius < -273.15m)
		   {
			  throw new ArgumentOutOfRangeException(nameof(temperature), "Temperature cannot be below absolute zero.");
		   }

		   var converted = targetUnit switch
		   {
			  TemperatureUnit.Celsius => celsius,
			  TemperatureUnit.Fahrenheit => celsius * 9m / 5m + 32m,
			  TemperatureUnit.Kelvin => celsius + 273.15m,
			  _ => throw new ArgumentOutOfRangeException(nameof(targetUnit))
		   };

		   return new Temperature(converted, targetUnit);
	    }
	}
}
