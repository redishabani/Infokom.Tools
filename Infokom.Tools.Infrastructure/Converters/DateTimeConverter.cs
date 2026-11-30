using Infokom.Tools.Application.Converters;
using Infokom.Tools.Domain.Records;

namespace Infokom.Tools.Infrastructure.Converters
{
	public sealed class DateTimeConverter : IDateTimeConverter
	{
	    public DateTimeConversionResult Convert(DateTimeOffset value) => new(
		   value.ToUniversalTime(),
		   value.ToLocalTime(),
		   value.ToUnixTimeSeconds(),
		   value.ToUnixTimeMilliseconds());
	}
}
