namespace Infokom.Tools.Domain.Atomics
{
	[Flags]
	public enum PasswordCharacterSet
	{
	    None = 0,
	    Lowercase = 1,
	    Uppercase = 2,
	    Digits = 4,
	    Symbols = 8,
	    All = Lowercase | Uppercase | Digits | Symbols
	}
}
