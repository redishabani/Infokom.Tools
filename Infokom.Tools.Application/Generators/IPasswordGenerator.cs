using Infokom.Tools.Domain.Records;

namespace Infokom.Tools.Application.Generators
{
	public interface IPasswordGenerator
	{
	    GeneratedPassword Generate(PasswordOptions options);
	}
}
