namespace Infokom.Tools.Domain.Records
{
	public readonly record struct GuidName
	{
	    public string Value { get; }

	    private GuidName(string value) => this.Value = value;

	    public static GuidName Parse(string value)
	    {
		   ArgumentException.ThrowIfNullOrWhiteSpace(value);
		   return new GuidName(value);
	    }
	}
}
