using Infokom.Tools.Application.Converters;
using Infokom.Tools.Domain.Atomics;
using Infokom.Tools.Domain.Records;

namespace Infokom.Tools.Infrastructure.Converters
{
	public abstract class UnitConverter<TUnit> : IUnitConverter<TUnit>
	    where TUnit : struct, Enum
	{
	    private readonly Dictionary<TUnit, UnitDefinition<TUnit>> _definitions;

	    protected UnitConverter(IReadOnlyList<UnitDefinition<TUnit>> units)
	    {
		   ArgumentNullException.ThrowIfNull(units);
		   if (units.Count == 0)
		   {
			  throw new ArgumentException("A unit converter must have at least one unit definition.", nameof(units));
		   }

		   if (units.Any(unit => unit.ConversionFactorToBase <= 0m || string.IsNullOrWhiteSpace(unit.Name) || string.IsNullOrWhiteSpace(unit.Symbol)))
		   {
			  throw new ArgumentException("Unit definitions require a name, symbol, and positive conversion factor.", nameof(units));
		   }

			this.Units = Array.AsReadOnly(units.ToArray());
			this._definitions = this.Units.ToDictionary(unit => unit.Unit);
	    }

	    public IReadOnlyList<UnitDefinition<TUnit>> Units { get; }

	    public UnitConversionResult<TUnit> Convert(UnitConversionRequest<TUnit> request)
	    {
		   ArgumentNullException.ThrowIfNull(request);
		   var sourceDefinition = this.GetDefinition(request.Source.Unit);
		   var targetDefinition = this.GetDefinition(request.TargetUnit);
		   var baseValue = checked(request.Source.Value * sourceDefinition.ConversionFactorToBase);
		   var convertedValue = checked(baseValue / targetDefinition.ConversionFactorToBase);
		   var converted = new Measurement<TUnit>(convertedValue, request.TargetUnit);
		   return new UnitConversionResult<TUnit>(request.Source, converted, sourceDefinition, targetDefinition);
	    }

	    private UnitDefinition<TUnit> GetDefinition(TUnit unit) => this._definitions.TryGetValue(unit, out var definition)
		   ? definition
		   : throw new ArgumentOutOfRangeException(nameof(unit), unit, "No definition exists for the selected measurement unit.");
	}
}
