using ManufacturingInformationSystem.Data;
using Autofac;
using Repository.Pattern.DataContext;
using Repository.Pattern.Ef6;
using Repository.Pattern.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using Repository.Pattern.Infrastructure.Core;
using Service.Pattern.Service;
using Repository.Pattern.Infrastructure;
using Repository.Pattern.Repositories;
using Repository.Pattern.Ef6.Repositories;
using ManufacturingInformationSystem.Console;


namespace ManufacturingInformationSystem.Console
{
    public static class Bootstrapper
    {
        public static IContainer container { get; set; }
        public static void Run()
        {
            SetAutofac();
        }

        private static void SetAutofac()
        {
            var builder = new ContainerBuilder();
            builder.RegisterType<Entity>().As<IObjectState>().InstancePerLifetimeScope();
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkAsync>().InstancePerLifetimeScope();
            builder.RegisterType<ApplicationDBContext>().As<IDataContextAsync>().InstancePerLifetimeScope();
            builder.RegisterAssemblyTypes(typeof(ProjectSheetRepository).Assembly)
                .Where(t => t.Name.EndsWith("Repository"))
                .AsImplementedInterfaces().InstancePerLifetimeScope();
            builder.RegisterAssemblyTypes(typeof(ProjectSheetService).Assembly)
               .Where(t => t.Name.EndsWith("Service"))
               .AsImplementedInterfaces().InstancePerLifetimeScope();
            builder.RegisterType<AuthenticationHelper>().As<IAuthenticationHelper>().InstancePerLifetimeScope();
            container = builder.Build();

        }

        public static T Resolve<T>()
        {
            return container.Resolve<T>();
        }
    }
}