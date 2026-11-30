using Infokom.Tools.Domain.Atomics;

namespace Infokom.Tools.Application.Converters
{
	public interface ITemperatureConverter
	{
	    Temperature Convert(Temperature temperature, TemperatureUnit targetUnit);
	}
}
