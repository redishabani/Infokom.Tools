using Infokom.Tools.Domain.Atomics;

namespace Infokom.Tools.Domain.Records
{
	public sealed record UnitConversionResult<TUnit>(
	    Measurement<TUnit> Source,
	    Measurement<TUnit> Converted,
	    UnitDefinition<TUnit> SourceDefinition,
	    UnitDefinition<TUnit> TargetDefinition)
	    where TUnit : struct, Enum;
}
