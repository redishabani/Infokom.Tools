using System.Security.Cryptography;
using Infokom.Tools.Application.Generators;
using Infokom.Tools.Domain.Atomics;
using Infokom.Tools.Domain.Records;

namespace Infokom.Tools.Infrastructure.Generators
{
	public sealed class PasswordGenerator : IPasswordGenerator
	{
	    private const string Lowercase = "abcdefghijkmnopqrstuvwxyz";
	    private const string Uppercase = "ABCDEFGHJKLMNPQRSTUVWXYZ";
	    private const string Digits = "23456789";
	    private const string Symbols = "!@#$%^&*()-_=+[]{};:,.?/";
	    private const string Ambiguous = "0O1Il|`'\"";

	    public GeneratedPassword Generate(PasswordOptions options)
	    {
		   ArgumentNullException.ThrowIfNull(options);
		   if (options.Length is < 8 or > 128)
		   {
			  throw new ArgumentOutOfRangeException(nameof(options), "Password length must be between 8 and 128 characters.");
		   }

		   if (options.CharacterSets == PasswordCharacterSet.None || (options.CharacterSets & ~PasswordCharacterSet.All) != 0)
		   {
			  throw new ArgumentOutOfRangeException(nameof(options), "Select at least one supported character set.");
		   }

		   var sets = new List<string>(4);
		   AddSet(PasswordCharacterSet.Lowercase, Lowercase, options, sets);
		   AddSet(PasswordCharacterSet.Uppercase, Uppercase, options, sets);
		   AddSet(PasswordCharacterSet.Digits, Digits, options, sets);
		   AddSet(PasswordCharacterSet.Symbols, Symbols, options, sets);
		   if (options.Length < sets.Count)
		   {
			  throw new ArgumentOutOfRangeException(nameof(options), "Password length must allow at least one character from every selected set.");
		   }

		   var allCharacters = string.Concat(sets);
		   var password = new char[options.Length];
		   var position = 0;
		   foreach (var characterSet in sets)
		   {
			  password[position++] = Choose(characterSet);
		   }

		   while (position < password.Length)
		   {
			  password[position++] = Choose(allCharacters);
		   }

		   for (var index = password.Length - 1; index > 0; index--)
		   {
			  var swapIndex = RandomNumberGenerator.GetInt32(index + 1);
			  (password[index], password[swapIndex]) = (password[swapIndex], password[index]);
		   }

		   return new GeneratedPassword(new string(password));
	    }

	    private static void AddSet(PasswordCharacterSet flag, string characters, PasswordOptions options, ICollection<string> sets)
	    {
		   if ((options.CharacterSets & flag) != 0)
		   {
			  sets.Add(options.ExcludeAmbiguousCharacters
				 ? new string(characters.Where(character => !Ambiguous.Contains(character)).ToArray())
				 : characters);
		   }
	    }

	    private static char Choose(string characters) => characters[RandomNumberGenerator.GetInt32(characters.Length)];
	}
}
