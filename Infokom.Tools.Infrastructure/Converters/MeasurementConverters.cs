using Infokom.Tools.Domain.Atomics;
using Infokom.Tools.Domain.Models;

namespace Infokom.Tools.Infrastructure.Converters
{
	public sealed class LengthConverter() : UnitConverter<LengthUnit>(UnitCatalog.Length);
	public sealed class AreaConverter() : UnitConverter<AreaUnit>(UnitCatalog.Area);
	public sealed class VolumeConverter() : UnitConverter<VolumeUnit>(UnitCatalog.Volume);
	public sealed class SpeedConverter() : UnitConverter<SpeedUnit>(UnitCatalog.Speed);
	public sealed class MassConverter() : UnitConverter<MassUnit>(UnitCatalog.Mass);
}
