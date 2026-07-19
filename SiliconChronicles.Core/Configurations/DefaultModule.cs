using Autofac;
using Microsoft.Extensions.Configuration;

namespace SiliconChronicles.Core.Configurations
{
    public class DefaultModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.Register(context =>
            {
                var configuration = context.Resolve<IConfiguration>();
                var appSettings = new AppSettings();
                configuration.GetSection("Options").Bind(appSettings);
                return appSettings;
            })
            .AsSelf()
            .SingleInstance();
        }
    }
}
