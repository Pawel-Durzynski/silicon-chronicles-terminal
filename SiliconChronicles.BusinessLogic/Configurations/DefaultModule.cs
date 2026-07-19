using Autofac;
using AutoMapper;
using NLog;

namespace SiliconChronicles.BusinessLogic.Configurations
{
    public class DefaultModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            var businessLogicAssembly = GetType().Assembly;

            builder.RegisterType<ServiceManager>()
                .As<IServiceManager>()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies)
                .InstancePerLifetimeScope();
            
            builder.RegisterAssemblyTypes(businessLogicAssembly)
                .Where(t => t.Name.EndsWith("Service")).AsImplementedInterfaces().InstancePerLifetimeScope()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);

            builder.Register(c => LogManager.GetCurrentClassLogger())
                .As<ILogger>()
                .InstancePerLifetimeScope();

            builder.RegisterType<MappingProfile>()
                .As<Profile>()
                .SingleInstance();
        }
    }
}
