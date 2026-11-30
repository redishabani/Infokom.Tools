using Infokom.Tools.Domain.Atomics;

namespace Infokom.Tools.Domain.Records
{
	public sealed record PasswordOptions(
	    int Length = 24,
	    PasswordCharacterSet CharacterSets = PasswordCharacterSet.All,
	    bool ExcludeAmbiguousCharacters = true);
}
