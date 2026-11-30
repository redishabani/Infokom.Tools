using Infokom.Tools.Application.Converters;
using Infokom.Tools.Domain.Atomics;

namespace Infokom.Tools.Infrastructure.Converters
{
	public sealed class NumberBaseConverter : INumberBaseConverter
	{
	    public NumberBaseValue Convert(NumberBaseValue value, NumberBase targetBase)
	    {
		   ArgumentNullException.ThrowIfNull(value);
		   if (!Enum.IsDefined(targetBase))
		   {
			  throw new ArgumentOutOfRangeException(nameof(targetBase));
		   }

		   return new NumberBaseValue(value.Value, targetBase);
	    }
	}
}
