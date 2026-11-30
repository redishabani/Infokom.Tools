using Infokom.Tools.Application.Converters;
using Infokom.Tools.Application.Generators;
using Infokom.Tools.Domain.Atomics;
using Infokom.Tools.Infrastructure.Converters;
using Infokom.Tools.Infrastructure.Generators;
using Microsoft.Extensions.DependencyInjection;

namespace Infokom.Tools.Infrastructure
{
	public static class DependencyInjection
	{
	    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
	    {
		   ArgumentNullException.ThrowIfNull(services);
		   services.AddSingleton<IQrCodeGenerator, QrCodeGenerator>();
		   services.AddSingleton<IGuidGenerator, GuidGenerator>();
		   services.AddSingleton<IPasswordGenerator, PasswordGenerator>();
		   services.AddSingleton<IMacAddressGenerator, MacAddressGenerator>();
		   services.AddSingleton<IColorConverter, ColorConverter>();
		   services.AddSingleton<INumberBaseConverter, NumberBaseConverter>();
		   services.AddSingleton<ITemperatureConverter, TemperatureConverter>();
		   services.AddSingleton<IDateTimeConverter, DateTimeConverter>();
		   services.AddSingleton<IUnitConverter<LengthUnit>, LengthConverter>();
		   services.AddSingleton<IUnitConverter<AreaUnit>, AreaConverter>();
		   services.AddSingleton<IUnitConverter<VolumeUnit>, VolumeConverter>();
		   services.AddSingleton<IUnitConverter<SpeedUnit>, SpeedConverter>();
		   services.AddSingleton<IUnitConverter<MassUnit>, MassConverter>();
		   return services;
	    }
	}
}
