using Infokom.Tools.Domain.Records;

namespace Infokom.Tools.Application.Converters
{
	public interface IUnitConverter<TUnit>
	    where TUnit : struct, Enum
	{
	    IReadOnlyList<UnitDefinition<TUnit>> Units { get; }
	    UnitConversionResult<TUnit> Convert(UnitConversionRequest<TUnit> request);
	}
}
