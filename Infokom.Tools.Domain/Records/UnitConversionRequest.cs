using Infokom.Tools.Domain.Atomics;

namespace Infokom.Tools.Domain.Records
{
	public sealed record UnitConversionRequest<TUnit>(Measurement<TUnit> Source, TUnit TargetUnit)
	    where TUnit : struct, Enum;
}
