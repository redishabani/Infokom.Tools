namespace Infokom.Tools.Domain.Atomics
{
	public readonly record struct MacAddress(
	    byte Octet1,
	    byte Octet2,
	    byte Octet3,
	    byte Octet4,
	    byte Octet5,
	    byte Octet6,
	    MacAddressFormat Format,
	    MacAddressType Type,
	    bool LocallyAdministered)
	{
	    public override string ToString() => this.Format switch
	    {
		   MacAddressFormat.ColonSeparated => $"{this.Octet1:X2}:{this.Octet2:X2}:{this.Octet3:X2}:{this.Octet4:X2}:{this.Octet5:X2}:{this.Octet6:X2}",
		   MacAddressFormat.HyphenSeparated => $"{this.Octet1:X2}-{this.Octet2:X2}-{this.Octet3:X2}-{this.Octet4:X2}-{this.Octet5:X2}-{this.Octet6:X2}",
		   MacAddressFormat.CiscoDot => $"{this.Octet1:X2}{this.Octet2:X2}.{this.Octet3:X2}{this.Octet4:X2}.{this.Octet5:X2}{this.Octet6:X2}",
		   _ => throw new ArgumentOutOfRangeException(nameof(this.Format), this.Format, "Unsupported MAC address format.")
	    };
	}
}
