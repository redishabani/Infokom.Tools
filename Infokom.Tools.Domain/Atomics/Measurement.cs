namespace Infokom.Tools.Domain.Atomics
{
	public readonly record struct Measurement<TUnit>(decimal Value, TUnit Unit) where TUnit : struct, Enum;
}
