using ManufacturingInformationSystem.Data;
using Autofac;
using Autofac.Integration.Mvc;
using Repository.Pattern.DataContext;
using Repository.Pattern.Ef6;
using Repository.Pattern.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using Repository.Pattern.Infrastructure.Core;
using ManufacturingInformationSystem.UI.Utility;
using Service.Pattern.Service;
using Repository.Pattern.Infrastructure;
using Repository.Pattern.Repositories;
using Repository.Pattern.Ef6.Repositories;

namespace ManufacturingInformationSystem.UI.App_Start
{
    public static class Bootstrapper
    {
        public static void Run()
        {
            SetAutofac();
        }

        private static void SetAutofac()
        {
            var builder = new ContainerBuilder();
            builder.RegisterControllers(Assembly.GetExecutingAssembly()).InstancePerRequest();
            builder.RegisterType<Entity>().As<IObjectState>().InstancePerRequest();
            builder.RegisterType<UnitOfWork>().As<IUnitOfWorkAsync>().InstancePerRequest();
            builder.RegisterType<ApplicationDBContext>().As<IDataContextAsync>().InstancePerRequest();
            builder.RegisterAssemblyTypes(typeof(ApplicationUserRepository).Assembly)
                .Where(t => t.Name.EndsWith("Repository"))
                .AsImplementedInterfaces().InstancePerRequest();
            builder.RegisterAssemblyTypes(typeof(RoleManagementService).Assembly)
               .Where(t => t.Name.EndsWith("Service"))
               .AsImplementedInterfaces().InstancePerRequest();
            builder.RegisterFilterProvider();
            builder.RegisterType<AuthenticationHelper>().As<IAuthenticationHelper>().InstancePerRequest();
            IContainer container = builder.Build();
            DependencyResolver.SetResolver(new AutofacDependencyResolver(container));
        }
    }
}