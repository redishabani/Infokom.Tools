namespace Infokom.Tools.Domain.Records
{
	public sealed record UnitDefinition<TUnit>(
	    TUnit Unit,
	    string Name,
	    string Symbol,
	    string Description,
	    decimal ConversionFactorToBase)
	    where TUnit : struct, Enum;
}
