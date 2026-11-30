using Infokom.Tools.Domain.Atomics;

namespace Infokom.Tools.Application.Converters
{
	public interface INumberBaseConverter
	{
	    NumberBaseValue Convert(NumberBaseValue value, NumberBase targetBase);
	}
}
