using Infokom.Tools.Domain.Atomics;

namespace Infokom.Tools.Domain.Records
{
	public sealed record TemperatureConversionRequest(Temperature Source, TemperatureUnit TargetUnit);
}
