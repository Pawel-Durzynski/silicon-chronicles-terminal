using Autofac;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace SiliconChronicles.BusinessLogic.Configurations
{
    public class AutoMapperModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder
                .Register(context =>
                {
                    var profiles = context.Resolve<IEnumerable<Profile>>();
                    var loggerFactory = context.Resolve<ILoggerFactory>();
                    var mapperConfiguration = new MapperConfiguration(configurationExpression =>
                    {
                        foreach (var profile in profiles)
                        {
                            configurationExpression.AddProfile(profile);
                        }
                    }, loggerFactory);
                    var mapper = mapperConfiguration.CreateMapper();
                    return mapper;
                })
                .As<IMapper>()
                .SingleInstance();
        }
    }
}
