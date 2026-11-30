using Infokom.Tools.Domain.Records;

namespace Infokom.Tools.Application.Converters
{
	public interface IDateTimeConverter
	{
	    DateTimeConversionResult Convert(DateTimeOffset value);
	}
}
